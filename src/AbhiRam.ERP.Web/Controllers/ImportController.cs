using System.Text.Json;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed record PlanRow(int Row, string? Day, DateOnly? Date, string Phase, string? Sprint, string Title, string? Details, string? Deliverable, string? Routine, decimal Hours);

public sealed class ImportVm
{
    public string? Token { get; set; }
    public string? FileName { get; set; }
    public List<string> Sheets { get; set; } = [];
    public string? Sheet { get; set; }
    public List<PlanRow> Rows { get; set; } = [];
    public List<SelectListItem> Projects { get; set; } = [];
    public List<SelectListItem> People { get; set; } = [];
    public Dictionary<string, long?> PhaseProject { get; set; } = [];
}

/// <summary>Imports a daily task plan (such as the interns' 6-month plan) from Excel as project tasks with dates and estimates.</summary>
public class ImportController(IAppDbContext db, ProjectService projects) : ErpController
{
    private static readonly string[] TitleHeaders = ["main task", "task", "title"];
    private static string TempFile(string token) => Path.Combine(Path.GetTempPath(), $"erp-import-{token}.xlsx");

    public IActionResult Index() { Require("Projects.Create"); return View(new ImportVm()); }

    [HttpPost, RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> Upload(IFormFile? file)
    {
        Require("Projects.Create");
        if (file is null || file.Length == 0 || !file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) { Fail("Choose an .xlsx file."); return RedirectToAction(nameof(Index)); }
        var token = Guid.NewGuid().ToString("N");
        await using (var fs = System.IO.File.Create(TempFile(token))) await file.CopyToAsync(fs);
        using var wb = new XLWorkbook(TempFile(token));
        var sheets = wb.Worksheets.Where(ws => FindHeader(ws) is not null).Select(ws => ws.Name).ToList();
        if (sheets.Count == 0) { Fail("No sheet has a 'Main task' or 'Task' column in its first 10 rows."); return RedirectToAction(nameof(Index)); }
        return RedirectToAction(nameof(Preview), new { token, sheet = sheets.FirstOrDefault(s => s.Contains("Daily", StringComparison.OrdinalIgnoreCase)) ?? sheets[0], name = file.FileName });
    }

    public async Task<IActionResult> Preview(string token, string sheet, string? name, long? assignee)
    {
        Require("Projects.Create");
        if (!Guid.TryParseExact(token, "N", out _) || !System.IO.File.Exists(TempFile(token))) { Fail("The upload has expired. Upload the file again."); return RedirectToAction(nameof(Index)); }
        using var wb = new XLWorkbook(TempFile(token));
        var vm = new ImportVm { Token = token, FileName = name, Sheet = sheet, Sheets = wb.Worksheets.Where(ws => FindHeader(ws) is not null).Select(ws => ws.Name).ToList() };
        vm.Rows = Read(wb.Worksheet(sheet));
        var projs = await projects.Visible().Where(p => p.Status != ProjectStatus.Cancelled && p.Status != ProjectStatus.Completed).OrderBy(p => p.Name).ToListAsync();
        vm.Projects = projs.Select(p => new SelectListItem(p.DisplayName, p.Id.ToString())).ToList();
        vm.People = await Lookups.EmployeesAsync(db, assignee);
        // Guess the project for each phase: a project whose name appears in the phase, else the project named in the sheet title, else the first.
        var sheetGuess = projs.FirstOrDefault(p => vm.Rows.Take(40).Any(r => r.Phase.Contains(p.Name, StringComparison.OrdinalIgnoreCase)));
        foreach (var phase in vm.Rows.Select(r => r.Phase).Distinct())
            vm.PhaseProject[phase] = (projs.FirstOrDefault(p => phase.Contains(p.Name, StringComparison.OrdinalIgnoreCase) || phase.Contains(p.Code, StringComparison.OrdinalIgnoreCase)) ?? sheetGuess ?? projs.FirstOrDefault())?.Id;
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Confirm(string token, string sheet, long assigneeId, Dictionary<string, long> phaseProject, bool skipExisting = true)
    {
        Require("Projects.Create");
        if (!Guid.TryParseExact(token, "N", out _) || !System.IO.File.Exists(TempFile(token))) { Fail("The upload has expired. Upload the file again."); return RedirectToAction(nameof(Index)); }
        List<PlanRow> rows;
        using (var wb = new XLWorkbook(TempFile(token))) rows = Read(wb.Worksheet(sheet));
        int created = 0, skipped = 0;
        var errors = new List<string>();
        var memberChecked = new HashSet<long>();
        foreach (var r in rows)
        {
            if (!phaseProject.TryGetValue(r.Phase, out var pid) || pid == 0) { skipped++; continue; }
            if (memberChecked.Add(pid) && !await db.Set<ProjectMember>().AnyAsync(m => m.ProjectId == pid && m.EmployeeId == assigneeId))
            {
                try { await projects.AddMemberAsync(pid, assigneeId, ProjectRole.Intern, 100, false); }
                catch (Exception ex) when (ex is BusinessRuleException or ForbiddenException) { errors.Add(ex.Message); continue; }
            }
            if (skipExisting && await db.Set<WorkItem>().AnyAsync(w => w.ProjectId == pid && w.AssigneeId == assigneeId && w.Title == Trim(r.Title, 200) && w.DueDate == r.Date)) { skipped++; continue; }
            var desc = string.Join("\n\n", new[] { r.Details, r.Routine is null ? null : "Daily routine: " + r.Routine, r.Sprint is null ? null : $"Plan: {r.Phase} · {r.Sprint} · day {r.Day}" }.Where(x => !string.IsNullOrWhiteSpace(x)));
            try
            {
                await projects.CreateItemAsync(new WorkItem
                {
                    ProjectId = pid, AssigneeId = assigneeId, Title = Trim(r.Title, 200), Description = Trim(desc, 8000), AcceptanceCriteria = Trim(r.Deliverable, 4000),
                    StartDate = r.Date, DueDate = r.Date, EstimatedHours = r.Hours, Type = WorkItemType.Task, Priority = Priority.Medium,
                }, notify: false);
                created++;
            }
            catch (Exception ex) when (ex is BusinessRuleException or ForbiddenException) { errors.Add($"Row {r.Row}: {ex.Message}"); }
        }
        System.IO.File.Delete(TempFile(token));
        if (created > 0) await HttpContext.RequestServices.GetRequiredService<INotifier>().NotifyEmployeeAsync(assigneeId, $"{created} tasks from your plan were added. See My tasks.", "/WorkItems/My?view=week");
        if (errors.Count > 0) Fail(string.Join(" ", errors.Distinct().Take(5)));
        Success($"Imported {created} task(s); skipped {skipped}.");
        return Redirect($"/Projects");
    }

    private static string Trim(string? s, int max) => s is null ? "" : s.Length <= max ? s : s[..max];

    private static (int Row, Dictionary<string, int> Cols)? FindHeader(IXLWorksheet ws)
    {
        for (var r = 1; r <= 10; r++)
        {
            var cols = new Dictionary<string, int>();
            foreach (var c in ws.Row(r).CellsUsed()) { var t = c.GetString().Trim().ToLowerInvariant(); if (t.Length > 0) cols.TryAdd(t, c.Address.ColumnNumber); }
            if (TitleHeaders.Any(cols.ContainsKey)) return (r, cols);
        }
        return null;
    }

    private static List<PlanRow> Read(IXLWorksheet ws)
    {
        var h = FindHeader(ws) ?? throw new BusinessRuleException("No task column found.");
        string? Get(IXLRow row, params string[] names)
        {
            foreach (var n in names) if (h.Cols.TryGetValue(n, out var c)) { var s = row.Cell(c).GetFormattedString().Trim(); return s.Length == 0 ? null : s; }
            return null;
        }
        DateOnly? GetDate(IXLRow row)
        {
            if (!h.Cols.TryGetValue("date", out var c)) return null;
            var cell = row.Cell(c);
            if (cell.DataType == XLDataType.DateTime) return DateOnly.FromDateTime(cell.GetDateTime());
            return DateOnly.TryParse(cell.GetString(), out var d) ? d : null;
        }
        var list = new List<PlanRow>();
        var last = ws.LastRowUsed()?.RowNumber() ?? h.Row;
        for (var r = h.Row + 1; r <= last; r++)
        {
            var row = ws.Row(r);
            var title = Get(row, TitleHeaders);
            if (string.IsNullOrWhiteSpace(title)) continue;
            var hoursText = Get(row, "est. hours", "estimated hours", "hours");
            list.Add(new PlanRow(r, Get(row, "day #", "day"), GetDate(row), Get(row, "phase", "project") ?? "General", Get(row, "sprint"), title,
                Get(row, "details / steps", "details", "description"), Get(row, "deliverable / acceptance criteria", "deliverable", "acceptance criteria"), Get(row, "daily routine"),
                decimal.TryParse(hoursText, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var hrs) ? Math.Round(hrs * 4) / 4 : 4));
        }
        return list;
    }
}
