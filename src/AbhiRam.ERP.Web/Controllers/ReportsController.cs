using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Crm;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed record ReportLink(string Section, string Title, string Description, string Url, string Icon, string Permission);

public class ReportsController(IAppDbContext db, ReportService reports, ProjectService projects, IClock clock) : ErpController
{
    public static readonly ReportLink[] Catalogue =
    [
        new("Finance", "Profit and loss", "Revenue, expenses and net result for any period", "/Finance/ProfitAndLoss", "graph-up", "Finance.View"),
        new("Finance", "Balance sheet", "Assets, liabilities and equity at a date", "/Finance/BalanceSheet", "layout-split", "Finance.View"),
        new("Finance", "Trial balance", "Debit and credit totals by account", "/Finance/TrialBalance", "table", "Finance.View"),
        new("Finance", "Budget vs actual", "Spending against the year's budget", "/Finance/BudgetVsActual", "bar-chart", "Finance.View"),
        new("Banking", "Cash position", "Balance of each bank account, INR and USD", "/Reports/Banks", "safe", "Banking.View"),
        new("Governance", "Cap table", "Shareholding by person, with history", "/Reports/CapTable", "pie-chart-fill", "Governance.View"),
        new("Projects", "Project health", "Open, overdue and completed work with cost", "/Reports/Projects", "heart-pulse", "Projects.View"),
        new("Projects", "Utilization", "Hours by person and project, billable share and labour cost", "/Reports/Utilization", "speedometer2", "Timesheets.View"),
        new("HR", "Payroll and stipend runs", "Monthly pay, deductions and payment status", "/Payroll", "cash-coin", "Payroll.View"),
        new("HR", "Onboarding tracker", "Joiners and checklist progress", "/Onboarding", "list-check", "HR.View"),
        new("CRM", "Sales pipeline", "Leads by stage and value", "/Crm/Pipeline", "bar-chart-steps", "CRM.View"),
        new("Admin", "Audit log", "Who changed what and when", "/Admin/Audit", "clock-history", "Admin.View"),
    ];

    public IActionResult Index() { Require("Reports.View"); return View(Catalogue.Where(r => Me.Has(r.Permission)).ToList()); }

    public async Task<IActionResult> Banks()
    {
        Require("Banking.View");
        var c = await db.Set<Company>().FindAsync(Me.RequireCompany());
        ViewBag.Base = c?.BaseCurrency ?? "INR";
        ViewBag.Rate = await reports.LatestRateAsync("USD", "INR");
        ViewBag.Threshold = c?.LowCashThreshold ?? 0;
        return View(await reports.BankBalancesAsync(c?.BaseCurrency ?? "INR"));
    }

    public async Task<IActionResult> CapTable(DateOnly? asOf)
    {
        Require("Governance.View");
        var d = asOf ?? clock.Today;
        ViewBag.AsOf = d;
        ViewBag.History = await db.Set<Domain.Governance.ShareholdingEntry>().OrderByDescending(e => e.EntryDate).ToListAsync();
        ViewBag.Names = await db.Set<Domain.Governance.Shareholder>().ToDictionaryAsync(s => s.Id, s => s.FullName);
        return View(await reports.CapTableAsync(d));
    }

    public async Task<IActionResult> Projects() => View(await reports.ProjectHealthAsync(projects.Visible().Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.Planned || p.Status == ProjectStatus.OnHold)));

    public async Task<IActionResult> Utilization(DateOnly? from, DateOnly? to, bool excel = false)
    {
        Require("Timesheets.View");
        var f = from ?? new DateOnly(clock.Today.Year, clock.Today.Month, 1); var t = to ?? clock.Today;
        var rows = await reports.UtilizationAsync(f, t);
        if (excel)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("Utilization");
            ws.Cell(1, 1).InsertTable(rows.Select(r => new { r.Person, r.Project, r.Hours, r.Billable, LabourCost = r.Cost }));
            ws.Columns().AdjustToContents();
            var ms = new MemoryStream(); wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"utilization-{f:yyyyMMdd}-{t:yyyyMMdd}.xlsx");
        }
        ViewBag.Period = new PeriodVm { From = f, To = t };
        return View(rows);
    }
}

public class CrmController(IAppDbContext db, IClock clock) : ErpController
{
    public async Task<IActionResult> Pipeline()
    {
        Require("CRM.View");
        ViewBag.Today = clock.Today;
        return View(await db.Set<Lead>().Where(l => l.Status != LeadStatus.Lost || l.ModifiedAtUtc > DateTime.UtcNow.AddDays(-30)).OrderByDescending(l => l.EstimatedValue).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Move(long id, LeadStatus to)
    {
        if (!Me.Has("CRM.Edit")) return BadRequest(new { ok = false, error = "You need CRM.Edit to move leads." });
        var lead = await db.Set<Lead>().FindAsync(id);
        if (lead is null) return NotFound();
        if (to == LeadStatus.Lost && string.IsNullOrWhiteSpace(lead.LostReason)) return BadRequest(new { ok = false, error = "Open the lead and record why it was lost first." });
        lead.Status = to;
        await db.SaveChangesAsync();
        return Json(new { ok = true });
    }
}

public sealed class ProductCardVm { public Product Product { get; init; } = null!; public int Projects; public int OpenTasks; public int Roadmap; public Release? NextRelease; public Release? LastRelease; public int Feedback; public double? Satisfaction; }

public class ProductsController(IAppDbContext db) : ErpController
{
    public async Task<IActionResult> Index()
    {
        Require("Products.View");
        var list = await db.Set<Product>().OrderBy(p => p.Name).ToListAsync();
        var cards = new List<ProductCardVm>();
        foreach (var p in list)
        {
            var projIds = await db.Set<Project>().Where(x => x.ProductId == p.Id).Select(x => x.Id).ToListAsync();
            var releases = await db.Set<Release>().Where(r => r.ProductId == p.Id).ToListAsync();
            var fb = await db.Set<ProductFeedback>().Where(f => f.ProductId == p.Id).ToListAsync();
            cards.Add(new ProductCardVm
            {
                Product = p, Projects = projIds.Count,
                OpenTasks = await db.Set<WorkItem>().CountAsync(w => projIds.Contains(w.ProjectId) && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled),
                Roadmap = await db.Set<RoadmapItem>().CountAsync(r => r.ProductId == p.Id),
                NextRelease = releases.Where(r => r.ReleasedOn == null).OrderBy(r => r.PlannedDate).FirstOrDefault(),
                LastRelease = releases.Where(r => r.ReleasedOn != null).OrderByDescending(r => r.ReleasedOn).FirstOrDefault(),
                Feedback = fb.Count, Satisfaction = fb.Where(f => f.Satisfaction != null).Select(f => (double)f.Satisfaction!).DefaultIfEmpty().Average() is var avg && fb.Any(f => f.Satisfaction != null) ? avg : null,
            });
        }
        return View(cards);
    }
}
