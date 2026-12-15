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

public sealed class WorkItemDetailsVm
{
    public WorkItem Item { get; init; } = null!;
    public bool CanLead { get; init; }
    public bool IsMine { get; init; }
    public List<(WorkItemComment Comment, string Author)> Comments { get; init; } = [];
    public List<TimesheetEntry> Time { get; init; } = [];
    public string? Reporter { get; init; }
}

public sealed class MyTasksVm
{
    public List<WorkItem> Items { get; init; } = [];
    public string View { get; init; } = "open";
}

public class WorkItemsController(IAppDbContext db, ProjectService projects, IClock clock) : ErpController
{
    public async Task<IActionResult> My(string view = "open")
    {
        var me = Me.EmployeeId ?? -1;
        var q = db.Set<WorkItem>().Include(w => w.Project).Where(w => w.AssigneeId == me);
        var today = clock.Today;
        q = view switch
        {
            "today" => q.Where(w => (w.StartDate <= today || w.DueDate <= today) && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled),
            "week" => q.Where(w => w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled && w.DueDate <= today.AddDays(7)),
            "done" => q.Where(w => w.Status == WorkItemStatus.Completed),
            _ => q.Where(w => w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled),
        };
        return View(new MyTasksVm { Items = await q.OrderBy(w => w.DueDate == null).ThenBy(w => w.DueDate).ThenByDescending(w => w.Priority).Take(500).ToListAsync(), View = view });
    }

    public async Task<IActionResult> Create(long? projectId)
    {
        var list = await projects.Visible().Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.Planned).OrderBy(p => p.Name).ToListAsync();
        if (list.Count == 0) { Fail("You are not a member of any active project yet."); return Redirect("/Projects"); }
        var pid = projectId ?? list[0].Id;
        var item = new WorkItem { ProjectId = pid, AssigneeId = Me.EmployeeId, StartDate = clock.Today, DueDate = clock.Today, EstimatedHours = 4, Type = WorkItemType.Task };
        await FormLists(item, list);
        return View("Edit", item);
    }

    public async Task<IActionResult> Edit(long id)
    {
        var item = await projects.GetItemAsync(id);
        await FormLists(item, await projects.Visible().OrderBy(p => p.Name).ToListAsync());
        return View(item);
    }

    private async Task FormLists(WorkItem w, List<Project> list)
    {
        ViewBag.Projects = list.Select(p => new SelectListItem(p.DisplayName, p.Id.ToString(), p.Id == w.ProjectId)).ToList();
        var members = await db.Set<ProjectMember>().Include(m => m.Employee).Where(m => m.ProjectId == w.ProjectId).ToListAsync();
        ViewBag.People = members.Where(m => m.Employee != null).Select(m => new SelectListItem(m.Employee!.FullName, m.EmployeeId.ToString(), m.EmployeeId == w.AssigneeId)).ToList();
        ViewBag.Sprints = (await db.Set<Sprint>().Where(s => s.ProjectId == w.ProjectId && s.Status != SprintStatus.Closed).ToListAsync()).Select(s => new SelectListItem(s.Name, s.Id.ToString(), s.Id == w.SprintId)).ToList();
        ViewBag.Milestones = (await db.Set<Milestone>().Where(s => s.ProjectId == w.ProjectId).ToListAsync()).Select(s => new SelectListItem(s.Name, s.Id.ToString(), s.Id == w.MilestoneId)).ToList();
        ViewBag.CanLead = await projects.CanLeadAsync(w.ProjectId);
    }

    /// <summary>People of a project, for the assignee dropdown when the project changes.</summary>
    public async Task<IActionResult> Members(long projectId)
    {
        await projects.GetVisibleAsync(projectId);
        var members = await db.Set<ProjectMember>().Include(m => m.Employee).Where(m => m.ProjectId == projectId).ToListAsync();
        return Json(members.Where(m => m.Employee != null).Select(m => new { id = m.EmployeeId, name = m.Employee!.FullName }));
    }

    [HttpPost]
    public async Task<IActionResult> Save(WorkItem input)
    {
        ModelState.Remove(nameof(WorkItem.Key));
        if (!ModelState.IsValid) { await FormLists(input, await projects.Visible().ToListAsync()); return View("Edit", input); }
        try
        {
            if (input.Id == 0)
            {
                var w = await projects.CreateItemAsync(input);
                Success($"Task {w.Key} created.");
                return RedirectToAction(nameof(Details), new { id = w.Id });
            }
            await projects.UpdateItemAsync(input);
            Success("Task saved.");
            return RedirectToAction(nameof(Details), new { id = input.Id });
        }
        catch (BusinessRuleException ex) { Fail(ex.Message); }
        catch (ForbiddenException ex) { Fail(ex.Message); }
        await FormLists(input, await projects.Visible().ToListAsync());
        return View("Edit", input);
    }

    public async Task<IActionResult> Details(long id)
    {
        var w = await projects.GetItemAsync(id);
        var comments = await db.Set<WorkItemComment>().Where(c => c.WorkItemId == id).OrderBy(c => c.CreatedAtUtc).ToListAsync();
        var ids = comments.Select(c => c.AuthorEmployeeId).Append(w.ReporterId).Where(x => x != null).Distinct().ToList();
        var names = await db.Set<Employee>().Where(e => ids.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.FullName);
        return View(new WorkItemDetailsVm
        {
            Item = w, CanLead = await projects.CanLeadAsync(w.ProjectId), IsMine = w.AssigneeId == Me.EmployeeId,
            Comments = comments.Select(c => (c, c.AuthorEmployeeId is { } a ? names.GetValueOrDefault(a, "Someone") : c.CreatedBy ?? "System")).ToList(),
            Time = await db.Set<TimesheetEntry>().Where(t => t.WorkItemId == id).OrderByDescending(t => t.Date).ToListAsync(),
            Reporter = w.ReporterId is { } r ? names.GetValueOrDefault(r) : null,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Move(long id, WorkItemStatus to)
    {
        try
        {
            await projects.MoveAsync(id, to);
            if (IsAjax) return Json(new { ok = true });
            Success($"Moved to {EntityMeta.Format(to)}.");
        }
        catch (BusinessRuleException ex) { if (IsAjax) return BadRequest(new { ok = false, error = ex.Message }); Fail(ex.Message); }
        catch (ForbiddenException ex) { if (IsAjax) return BadRequest(new { ok = false, error = ex.Message }); Fail(ex.Message); }
        return RedirectToAction(nameof(Details), new { id });
    }

    private bool IsAjax => Request.Headers.ContainsKey("RequestVerificationToken");

    [HttpPost]
    public Task<IActionResult> Comment(long id, string body) =>
        Try(() => projects.CommentAsync(id, body), () => Redirect($"/WorkItems/Details/{id}#comments"), "Comment added.");

    [HttpPost]
    public async Task<IActionResult> Review(long id, ReviewStatus review)
    {
        return await Try(async () =>
        {
            var w = await projects.GetItemAsync(id);
            await projects.EnsureCanLeadAsync(w.ProjectId);
            if (w.AssigneeId is { } a && a == Me.EmployeeId) throw new BusinessRuleException("You cannot review your own task.");
            w.ReviewStatus = review;
            if (review == ReviewStatus.ChangesRequested && w.Status is WorkItemStatus.CodeReview or WorkItemStatus.QA) w.MoveTo(WorkItemStatus.InProgress, clock.UtcNow);
            await db.SaveChangesAsync();
        }, () => RedirectToAction(nameof(Details), new { id }), "Review recorded.");
    }
}
