using AbhiRam.ERP.Domain.Governance;
using System.Reflection;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Infrastructure.Persistence;
using AbhiRam.ERP.Web.Infrastructure;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class CrudListVm
{
    public required CrudEntry Entry { get; init; }
    public required List<FieldMeta> Columns { get; init; }
    public required List<(string Name, string Label, PropertyInfo Prop)> Computed { get; init; }
    public required List<Entity> Rows { get; init; }
    public required Dictionary<Type, Dictionary<long, string>> Lookups { get; init; }
    public bool CanCreate, CanEdit, CanDelete, CanExport;
}

public sealed class CrudEditVm
{
    public required CrudEntry Entry { get; init; }
    public required Entity Item { get; init; }
    public required List<FieldMeta> Fields { get; init; }
    public required Dictionary<Type, Dictionary<long, string>> Lookups { get; init; }
    public bool IsNew => Item.Id == 0;
    public bool ReadOnly { get; init; }
    public string? ReadOnlyReason { get; init; }
    public bool CanDelete { get; init; }
    public bool ShowSensitive { get; init; }
    public string? WorkflowStatus { get; init; }
}

/// <summary>
/// Generic list / create / edit / delete / export for every registered business list. Permission "Module.Action" is
/// checked on the server for each request; sensitive fields need HRSensitive.View and their reads are logged.
/// </summary>
[Route("m/{entity}")]
public sealed class CrudController(ErpDbContext db) : ErpController
{
    private CrudEntry Entry(string entity) => CrudRegistry.Find(entity) ?? throw new BusinessRuleException($"Unknown list '{entity}'.");
    private bool Can(CrudEntry e, string action) => Me.Has($"{e.Module}.{action}");
    private bool SelfOnly(CrudEntry e) => e.SelfService && !Can(e, "View");

    private IQueryable<object> Rows(CrudEntry e)
    {
        var q = EntityMeta.Query(db, e.Type);
        if (e.Type == typeof(Company)) q = q.Where(x => ((Company)x).Id == (Me.CompanyId ?? -1));
        if (SelfOnly(e)) { var me = Me.EmployeeId ?? -1; q = q.Where(x => EF.Property<long>(x, "EmployeeId") == me); }
        return q;
    }

    private void EnsureView(CrudEntry e) { if (!Can(e, "View") && !e.SelfService) Require($"{e.Module}.View"); }

    private async Task<Dictionary<Type, Dictionary<long, string>>> LookupsAsync(IEnumerable<FieldMeta> fields)
    {
        var result = new Dictionary<Type, Dictionary<long, string>>();
        foreach (var t in fields.Where(f => f.LookupType is not null).Select(f => f.LookupType!).Distinct())
            result[t] = await EntityMeta.LookupAsync(db, t);
        return result;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string entity)
    {
        var e = Entry(entity);
        EnsureView(e);
        if (e.Singleton)
        {
            var one = await Rows(e).Cast<Entity>().FirstOrDefaultAsync();
            return one is null ? RedirectToAction(nameof(Create), new { entity }) : RedirectToAction(nameof(Edit), new { entity, id = one.Id });
        }
        var fields = EntityMeta.Fields(e.Type);
        var cols = fields.Where(f => f.ListColumn && (!f.Sensitive || Me.Has("HRSensitive.View"))).ToList();
        var rows = await Rows(e).AsNoTracking().Cast<Entity>().OrderByDescending(x => x.Id).Take(5000).ToListAsync();
        return View("~/Views/Crud/Index.cshtml", new CrudListVm
        {
            Entry = e, Columns = cols, Computed = EntityMeta.ComputedListColumns(e.Type), Rows = rows, Lookups = await LookupsAsync(cols),
            CanCreate = Can(e, "Create") || e.SelfService, CanEdit = Can(e, "Edit") || e.SelfService, CanDelete = Can(e, "Delete"), CanExport = Can(e, "Export"),
        });
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create(string entity)
    {
        var e = Entry(entity);
        if (!e.SelfService) Require($"{e.Module}.Create");
        var item = (Entity)Activator.CreateInstance(e.Type)!;
        Defaults(item);
        return await EditView(e, item);
    }

    private void Defaults(Entity item)
    {
        var today = HttpContext.RequestServices.GetRequiredService<AbhiRam.ERP.Application.Abstractions.IClock>().Today;
        foreach (var p in item.GetType().GetProperties().Where(p => p.CanWrite && (p.PropertyType == typeof(DateOnly))))
            if ((DateOnly)p.GetValue(item)! == default) p.SetValue(item, today);
        if (item.GetType().GetProperty("EmployeeId") is { } ep && ep.PropertyType == typeof(long) && Me.EmployeeId is { } me) ep.SetValue(item, me);
        if (Request.Query.Count > 0)
            foreach (var p in item.GetType().GetProperties().Where(p => p.CanWrite && Request.Query.ContainsKey(p.Name)))
                try { p.SetValue(item, Convert.ChangeType(Request.Query[p.Name].ToString(), Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType)); } catch { /* ignore bad prefill */ }
    }

    [HttpGet("Edit/{id:long}")]
    public async Task<IActionResult> Edit(string entity, long id)
    {
        var e = Entry(entity);
        EnsureView(e);
        var item = await Rows(e).Cast<Entity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id) ?? throw new ForbiddenException("Record not found or not visible to you.");
        if (Me.Has("HRSensitive.View") && EntityMeta.Fields(e.Type).Any(f => f.Sensitive))
        {
            db.Set<DataAccessLog>().Add(new DataAccessLog { UserId = Me.UserId!, AtUtc = DateTime.UtcNow, EntityType = e.Key, EntityId = id.ToString(), Fields = string.Join(",", EntityMeta.Fields(e.Type).Where(f => f.Sensitive).Select(f => f.Name)) });
            await db.SaveChangesAsync();
        }
        return await EditView(e, item);
    }

    private async Task<IActionResult> EditView(CrudEntry e, Entity item)
    {
        var fields = EntityMeta.Fields(e.Type).Where(f => !f.Sensitive || Me.Has("HRSensitive.View")).ToList();
        if (SelfOnly(e)) fields = fields.Where(f => f.Name != "EmployeeId").ToList();
        var (ro, reason) = ReadOnlyState(e, item);
        return View("~/Views/Crud/Edit.cshtml", new CrudEditVm
        {
            Entry = e, Item = item, Fields = fields, Lookups = await LookupsAsync(fields), ReadOnly = ro, ReadOnlyReason = reason,
            CanDelete = Can(e, "Delete") && item.Id != 0 && !ro, ShowSensitive = Me.Has("HRSensitive.View"),
            WorkflowStatus = item.GetType().GetProperty("Status")?.GetValue(item) is { } s ? EntityMeta.EnumLabel(s) : null,
        });
    }

    private (bool, string?) ReadOnlyState(CrudEntry e, Entity item)
    {
        if (item.Id != 0 && !Can(e, "Edit") && !(e.SelfService && item.GetType().GetProperty("EmployeeId")?.GetValue(item) is long emp && emp == Me.EmployeeId))
            return (true, "You can view this record but not change it.");
        if (item is IPostable { IsPosted: true }) return (true, "Posted to the ledger. Posted records are never edited; reverse the journal entry if a correction is needed.");
        if (e.Workflow is not null && item.GetType().GetProperty("Status")?.GetValue(item) is DocStatus s && s is not (DocStatus.Draft or DocStatus.Rejected))
            return (true, $"This document is {EntityMeta.EnumLabel(s)} and is locked while in the approval workflow.");
        if (item is Offer { Status: not (OfferStatus.Draft) } o) return (true, $"This offer is {EntityMeta.EnumLabel(o.Status)}.");
        return (false, null);
    }

    [HttpPost("Create")]
    public Task<IActionResult> CreatePost(string entity) => Save(entity, 0);

    [HttpPost("Edit/{id:long}")]
    public Task<IActionResult> EditPost(string entity, long id) => Save(entity, id);

    private async Task<IActionResult> Save(string entity, long id)
    {
        var e = Entry(entity);
        Entity item;
        if (id == 0)
        {
            if (!e.SelfService) Require($"{e.Module}.Create");
            item = (Entity)Activator.CreateInstance(e.Type)!;
            Defaults(item);
        }
        else
        {
            item = await Rows(e).Cast<Entity>().FirstOrDefaultAsync(x => x.Id == id) ?? throw new ForbiddenException("Record not found or not visible to you.");
            var (ro, reason) = ReadOnlyState(e, item);
            if (ro) { Fail(reason!); return RedirectToAction(nameof(Edit), new { entity, id }); }
        }
        var editable = EntityMeta.Fields(e.Type).Where(f => !f.WorkflowManaged && (!f.Sensitive || Me.Has("HRSensitive.Edit") || (id == 0 && Me.Has("HRSensitive.View"))))
            .Where(f => !(SelfOnly(e) && f.Name == "EmployeeId")).Select(f => f.Name).ToArray();
        if (item is Employee emp && id == 0) emp.EmployeeCode = "pending";
        var vp = await Microsoft.AspNetCore.Mvc.ModelBinding.CompositeValueProvider.CreateAsync(ControllerContext);
        var ok = await TryUpdateModelAsync(item, e.Type, "", vp, m => editable.Contains(m.Name ?? ""));
        foreach (var key in ModelState.Keys.Where(k => !editable.Contains(k)).ToList()) ModelState.Remove(key);
        foreach (var f in EntityMeta.Fields(e.Type).Where(f => f.LookupType is not null && f.Prop.PropertyType == typeof(long) && editable.Contains(f.Name)))
            if ((long)f.Prop.GetValue(item)! == 0) { ModelState.AddModelError(f.Name, $"Choose a {f.Label.ToLowerInvariant()}."); ok = false; }
        if (!ok || !ModelState.IsValid)
        {
            Fail("Please correct the highlighted fields.");
            return await EditView(e, item);
        }
        try
        {
            await BeforeSaveAsync(item, id == 0);
            if (id == 0) db.Add(item);
            await db.SaveChangesAsync();
            await AfterSaveAsync(item, id == 0);
        }
        catch (BusinessRuleException ex) { Fail(ex.Message); return await EditView(e, item); }
        catch (DbUpdateConcurrencyException) { Fail("Someone else changed this record while you were editing. Reload and try again."); return await EditView(e, item); }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        { Fail("A record with the same code or date already exists."); return await EditView(e, item); }
        Success($"{char.ToUpper(e.Singular[0])}{e.Singular[1..]} saved.");
        return e.Workflow is not null && id == 0 ? Redirect($"/Workflow/{e.Workflow}/{item.Id}") : RedirectToAction(nameof(Edit), new { entity, id = item.Id });
    }

    /// <summary>Entity-specific rules that the generic screen must still respect.</summary>
    private async Task BeforeSaveAsync(Entity item, bool isNew)
    {
        switch (item)
        {
            case Employee emp when isNew:
                emp.EmployeeCode = await HttpContext.RequestServices.GetRequiredService<PeopleService>().NextEmployeeCodeAsync();
                break;
            case Internship i:
                if (i.PlannedEndDate <= i.StartDate) throw new BusinessRuleException("The planned end date must be after the start date.");
                if (isNew && i.Status == InternshipStatus.Offered) i.Status = InternshipStatus.Onboarding;
                break;
            case ExchangeRate r:
                r.FromCurrency = r.FromCurrency.ToUpperInvariant(); r.ToCurrency = r.ToCurrency.ToUpperInvariant();
                if (r.FromCurrency == r.ToCurrency) throw new BusinessRuleException("Choose two different currencies.");
                break;
            case Invoice inv when inv.Currency == Currency.INR: inv.ExchangeRate = 1; break;
            case Invoice inv when inv.ExchangeRate == 1:
                inv.ExchangeRate = await HttpContext.RequestServices.GetRequiredService<ReportService>().LatestRateAsync(inv.Currency, Currency.INR)
                                   ?? throw new BusinessRuleException($"Enter the {inv.Currency} to INR exchange rate for the invoice date (or add one under Exchange rates).");
                break;
            case ExpenseClaim x when isNew:
                x.EmployeeId = x.EmployeeId == 0 ? Me.EmployeeId ?? throw new BusinessRuleException("Your login is not linked to an employee record.") : x.EmployeeId;
                if (x.Currency == Currency.INR) x.ExchangeRate = 1;
                break;
            case ShareholdingEntry s when s.EntryType is ShareEntryType.TransferOut or ShareEntryType.Buyback:
                var held = await db.Set<AbhiRam.ERP.Domain.Governance.ShareholdingEntry>().Where(x => x.ShareholderId == s.ShareholderId && x.Id != s.Id).ToListAsync();
                if (held.Sum(x => x.SignedShares) < s.Shares) throw new BusinessRuleException("The shareholder does not hold that many shares.");
                break;
            case LedgerAccount la:
                if (la.ParentId == la.Id && la.Id != 0) throw new BusinessRuleException("An account cannot be its own parent.");
                break;
        }
    }

    private async Task AfterSaveAsync(Entity item, bool isNew)
    {
        if (item is Internship i && isNew && !await db.Set<OnboardingItem>().AnyAsync(o => o.EmployeeId == i.EmployeeId) && Me.Has("HR.Edit"))
        {
            await HttpContext.RequestServices.GetRequiredService<PeopleService>().CreateStandardOnboardingAsync(i.EmployeeId, i.MentorEmployeeId, i.StartDate);
            var emp = await db.Set<Employee>().FindAsync(i.EmployeeId);
            if (emp is not null && emp.EmploymentType != EmploymentType.Intern) { emp.EmploymentType = EmploymentType.Intern; await db.SaveChangesAsync(); }
            if (i.AllocatedProjectId is { } pid && !await db.Set<AbhiRam.ERP.Domain.Projects.ProjectMember>().AnyAsync(m => m.ProjectId == pid && m.EmployeeId == i.EmployeeId))
            {
                db.Add(new AbhiRam.ERP.Domain.Projects.ProjectMember { ProjectId = pid, EmployeeId = i.EmployeeId, Role = AbhiRam.ERP.Domain.Projects.ProjectRole.Intern, FromDate = i.StartDate });
                if (i.MentorEmployeeId is { } m && !await db.Set<AbhiRam.ERP.Domain.Projects.ProjectMember>().AnyAsync(x => x.ProjectId == pid && x.EmployeeId == m))
                    db.Add(new AbhiRam.ERP.Domain.Projects.ProjectMember { ProjectId = pid, EmployeeId = m, Role = AbhiRam.ERP.Domain.Projects.ProjectRole.Mentor, FromDate = i.StartDate });
                await db.SaveChangesAsync();
            }
            Success("Internship saved; the 12-step onboarding checklist was created and the intern was added to the allocated project.");
        }
        if (item is Internship j && !isNew && j.AllocatedProjectId is { } np && !await db.Set<AbhiRam.ERP.Domain.Projects.ProjectMember>().AnyAsync(m => m.ProjectId == np && m.EmployeeId == j.EmployeeId))
        {
            db.Add(new AbhiRam.ERP.Domain.Projects.ProjectMember { ProjectId = np, EmployeeId = j.EmployeeId, Role = AbhiRam.ERP.Domain.Projects.ProjectRole.Intern, FromDate = HttpContext.RequestServices.GetRequiredService<AbhiRam.ERP.Application.Abstractions.IClock>().Today });
            await db.SaveChangesAsync();
        }
    }

    [HttpPost("Delete/{id:long}")]
    public async Task<IActionResult> Delete(string entity, long id)
    {
        var e = Entry(entity);
        Require($"{e.Module}.Delete");
        var item = await Rows(e).Cast<Entity>().FirstOrDefaultAsync(x => x.Id == id) ?? throw new ForbiddenException();
        return await Try(async () =>
        {
            if (item is not ISoftDelete) throw new BusinessRuleException("This record cannot be deleted.");
            db.Remove(item);
            await db.SaveChangesAsync();
        }, () => RedirectToAction(nameof(Index), new { entity }), "Deleted. The record is kept in the audit history.");
    }

    [HttpGet("Export")]
    public async Task<IActionResult> Export(string entity)
    {
        var e = Entry(entity);
        Require($"{e.Module}.Export");
        var fields = EntityMeta.Fields(e.Type).Where(f => !f.Sensitive || Me.Has("HRSensitive.View")).ToList();
        var lookups = await LookupsAsync(fields);
        var rows = await Rows(e).AsNoTracking().Cast<Entity>().OrderBy(x => x.Id).ToListAsync();
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet(e.Title.Length > 31 ? e.Title[..31] : e.Title);
        ws.Cell(1, 1).Value = "Id";
        for (var c = 0; c < fields.Count; c++) ws.Cell(1, c + 2).Value = fields[c].Label;
        for (var r = 0; r < rows.Count; r++)
        {
            ws.Cell(r + 2, 1).Value = rows[r].Id;
            for (var c = 0; c < fields.Count; c++)
            {
                var v = fields[c].Prop.GetValue(rows[r]);
                ws.Cell(r + 2, c + 2).Value = fields[c].LookupType is { } lt && v is long l && lookups[lt].TryGetValue(l, out var name) ? name : v is decimal dm ? dm : EntityMeta.Format(v);
            }
        }
        ws.Row(1).Style.Font.Bold = true;
        ws.Columns().AdjustToContents(1, Math.Min(rows.Count + 1, 200));
        var ms = new MemoryStream();
        wb.SaveAs(ms);
        return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{e.Key}-{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }
}
