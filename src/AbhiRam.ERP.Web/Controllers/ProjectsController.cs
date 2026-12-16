using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class ProjectCardVm
{
    public Project Project { get; init; } = null!;
    public int Total { get; init; }
    public int Done { get; init; }
    public int Overdue { get; init; }
    public int Members { get; init; }
    public decimal Hours { get; init; }
    public int InProgress { get; init; }
    public List<string> MemberNames { get; init; } = [];
    public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Done / Total);
}

public sealed class ProjectDetailsVm
{
    public Project Project { get; init; } = null!;
    public bool CanLead { get; init; }
    public List<WorkItem> Items { get; init; } = [];
    public List<Milestone> Milestones { get; init; } = [];
    public List<ProjectRisk> Risks { get; init; } = [];
    public List<Sprint> Sprints { get; init; } = [];
    public List<SelectListItem> Employees { get; init; } = [];
    public Dictionary<long, decimal> HoursByPerson { get; init; } = [];
    public string? ProductName { get; init; }
    public string? ManagerName { get; init; }
    public string? LeadName { get; init; }
}

public sealed class BoardVm
{
    public Project Project { get; init; } = null!;
    public bool CanLead { get; init; }
    public List<WorkItem> Items { get; init; } = [];
    public long? Assignee { get; init; }
    public List<SelectListItem> People { get; init; } = [];
}

public static class Lookups
{
    public static async Task<List<SelectListItem>> EmployeesAsync(IAppDbContext db, long? selected = null, bool currentOnly = true) =>
        (await db.Set<Employee>().Where(e => !currentOnly || (e.EmploymentStatus != EmploymentStatus.Exited)).OrderBy(e => e.FirstName).ToListAsync())
        .Select(e => new SelectListItem(e.DisplayName, e.Id.ToString(), e.Id == selected)).ToList();

    public static List<SelectListItem> Enum<T>(T? selected = null) where T : struct, System.Enum =>
        System.Enum.GetValues<T>().Select(v => new SelectListItem(EntityMeta.Format(v), v.ToString(), selected is { } s && s.Equals(v))).ToList();
}

public class ProjectsController(IAppDbContext db, ProjectService projects, IClock clock) : ErpController
{
    public async Task<IActionResult> Index(string? status)
    {
        var list = await projects.Visible().OrderBy(p => p.Status).ThenBy(p => p.Name).ToListAsync();
        var ids = list.Select(p => p.Id).ToList();
        var today = clock.Today;
        var stats = await db.Set<WorkItem>().Where(w => ids.Contains(w.ProjectId)).GroupBy(w => w.ProjectId)
            .Select(g => new { g.Key, Total = g.Count(w => w.Status != WorkItemStatus.Cancelled), Done = g.Count(w => w.Status == WorkItemStatus.Completed),
                Overdue = g.Count(w => w.DueDate < today && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled), Hours = g.Sum(w => w.ActualHours),
                Busy = g.Count(w => w.Status == WorkItemStatus.InProgress || w.Status == WorkItemStatus.CodeReview || w.Status == WorkItemStatus.QA) })
            .ToDictionaryAsync(x => x.Key);
        var memberRows = await db.Set<ProjectMember>().Where(m => ids.Contains(m.ProjectId)).Select(m => new { m.ProjectId, m.Employee!.FirstName, m.Employee.LastName }).ToListAsync();
        var members = memberRows.GroupBy(m => m.ProjectId).ToDictionary(g => g.Key, g => g.Select(m => (m.FirstName + " " + m.LastName).Trim()).ToList());
        var cards = list.Where(p => status is null || p.Status.ToString() == status).Select(p =>
        {
            stats.TryGetValue(p.Id, out var s);
            return new ProjectCardVm { Project = p, Total = s?.Total ?? 0, Done = s?.Done ?? 0, Overdue = s?.Overdue ?? 0, Hours = s?.Hours ?? 0, InProgress = s?.Busy ?? 0,
                Members = members.GetValueOrDefault(p.Id)?.Count ?? 0, MemberNames = members.GetValueOrDefault(p.Id) ?? [] };
        }).ToList();
        ViewData["status"] = status;
        return View(cards);
    }

    public async Task<IActionResult> Create()
    {
        Require("Projects.Create");
        await FormLists(null);
        return View("Edit", new Project { StartDate = clock.Today, Code = "" });
    }

    public async Task<IActionResult> Edit(long id)
    {
        var p = await projects.GetVisibleAsync(id);
        await projects.EnsureCanLeadAsync(id);
        await FormLists(p);
        return View(p);
    }

    [HttpPost]
    public async Task<IActionResult> Save(Project input)
    {
        ModelState.Remove(nameof(Project.Members));
        if (!ModelState.IsValid) { await FormLists(input); return View("Edit", input); }
        try
        {
            if (input.Id == 0)
            {
                var p = await projects.CreateAsync(input);
                Success($"Project {p.Name} created.");
                return RedirectToAction(nameof(Details), new { id = p.Id });
            }
            await projects.EnsureCanLeadAsync(input.Id);
            var e = await db.FindOrThrow<Project>(input.Id);
            if (!Me.Has("Projects.Edit") && (e.ProjectManagerId != input.ProjectManagerId)) throw new ForbiddenException("Only someone with Projects.Edit can change the project manager.");
            e.Name = input.Name; e.Description = input.Description; e.Category = input.Category; e.ProductId = input.ProductId; e.CustomerId = input.CustomerId;
            e.ProjectManagerId = input.ProjectManagerId; e.TechLeadId = input.TechLeadId; e.StartDate = input.StartDate; e.ExpectedEndDate = input.ExpectedEndDate;
            e.Budget = input.Budget; e.ContractValue = input.ContractValue; e.ContractCurrency = input.ContractCurrency; e.Status = input.Status; e.Priority = input.Priority; e.Methodology = input.Methodology;
            await db.SaveChangesAsync();
            Success("Project saved.");
            return RedirectToAction(nameof(Details), new { id = e.Id });
        }
        catch (BusinessRuleException ex) { Fail(ex.Message); }
        catch (ForbiddenException ex) { Fail(ex.Message); }
        await FormLists(input);
        return View("Edit", input);
    }

    private async Task FormLists(Project? p)
    {
        ViewBag.Employees = await Lookups.EmployeesAsync(db);
        ViewBag.Products = (await db.Set<Product>().OrderBy(x => x.Name).ToListAsync()).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
        ViewBag.Customers = (await db.Set<Domain.Crm.Customer>().OrderBy(x => x.Name).ToListAsync()).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
    }

    public async Task<IActionResult> Details(long id)
    {
        var p = await projects.GetVisibleAsync(id);
        var items = await db.Set<WorkItem>().Include(w => w.Assignee).Where(w => w.ProjectId == id).OrderBy(w => w.DueDate == null).ThenBy(w => w.DueDate).ToListAsync();
        var hours = await db.Set<TimesheetEntry>().Where(t => t.ProjectId == id).GroupBy(t => t.EmployeeId).Select(g => new { g.Key, H = g.Sum(x => x.Hours) }).ToDictionaryAsync(x => x.Key, x => x.H);
        var names = await db.Set<Employee>().Where(e => e.Id == p.ProjectManagerId || e.Id == p.TechLeadId).ToDictionaryAsync(e => e.Id, e => e.FullName);
        return View(new ProjectDetailsVm
        {
            Project = p, CanLead = await projects.CanLeadAsync(id), Items = items,
            Milestones = await db.Set<Milestone>().Where(m => m.ProjectId == id).OrderBy(m => m.DueDate).ToListAsync(),
            Risks = await db.Set<ProjectRisk>().Where(m => m.ProjectId == id && m.Status != RiskStatus.Closed).ToListAsync(),
            Sprints = await db.Set<Sprint>().Where(m => m.ProjectId == id).OrderByDescending(m => m.StartDate).ToListAsync(),
            Employees = await Lookups.EmployeesAsync(db), HoursByPerson = hours,
            ProductName = p.ProductId is { } pid ? (await db.Set<Product>().FindAsync(pid))?.Name : null,
            ManagerName = p.ProjectManagerId is { } m1 ? names.GetValueOrDefault(m1) : null,
            LeadName = p.TechLeadId is { } m2 ? names.GetValueOrDefault(m2) : null,
        });
    }

    [HttpPost]
    public Task<IActionResult> AddMember(long id, long employeeId, ProjectRole role, int allocation = 100, bool billable = false) =>
        Try(() => projects.AddMemberAsync(id, employeeId, role, allocation, billable), () => RedirectToAction(nameof(Details), new { id }), "Member added.");

    [HttpPost]
    public Task<IActionResult> RemoveMember(long id, long memberId) =>
        Try(() => projects.RemoveMemberAsync(id, memberId), () => RedirectToAction(nameof(Details), new { id }), "Member removed.");

    public async Task<IActionResult> Board(long id, long? assignee)
    {
        var p = await projects.GetVisibleAsync(id);
        var q = db.Set<WorkItem>().Include(w => w.Assignee).Where(w => w.ProjectId == id && w.Status != WorkItemStatus.Cancelled);
        if (assignee is { } a) q = q.Where(w => w.AssigneeId == a);
        var people = p.Members.Where(m => m.Employee is not null).Select(m => new SelectListItem(m.Employee!.FullName, m.EmployeeId.ToString(), m.EmployeeId == assignee)).ToList();
        return View(new BoardVm { Project = p, CanLead = await projects.CanLeadAsync(id), Items = await q.OrderByDescending(w => w.Priority).ThenBy(w => w.DueDate).ToListAsync(), Assignee = assignee, People = people });
    }
}
