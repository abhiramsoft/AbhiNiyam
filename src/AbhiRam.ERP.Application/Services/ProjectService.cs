using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

/// <summary>Projects and tasks. People without Projects.View see only projects they are members of.</summary>
public sealed class ProjectService(IAppDbContext db, ICurrentUser user, IClock clock, NumberingService numbers, INotifier notifier)
{
    private static readonly ProjectRole[] LeadRoles = [ProjectRole.Manager, ProjectRole.TechLead, ProjectRole.Mentor];

    public IQueryable<Project> Visible()
    {
        var q = db.Set<Project>().AsQueryable();
        if (user.Has("Projects.View")) return q;
        var me = user.EmployeeId ?? -1;
        return q.Where(p => p.ProjectManagerId == me || p.TechLeadId == me || db.Set<ProjectMember>().Any(m => m.ProjectId == p.Id && m.EmployeeId == me));
    }

    public async Task<Project> GetVisibleAsync(long projectId)
        => await Visible().Include(p => p.Members).ThenInclude(m => m.Employee).SingleOrDefaultAsync(p => p.Id == projectId)
           ?? throw new ForbiddenException("This project does not exist or you are not a member of it.");

    public async Task<bool> CanLeadAsync(long projectId)
    {
        if (user.Has("Projects.Edit")) return true;
        var me = user.EmployeeId ?? -1;
        return await db.Set<Project>().AnyAsync(p => p.Id == projectId && (p.ProjectManagerId == me || p.TechLeadId == me))
               || await db.Set<ProjectMember>().AnyAsync(m => m.ProjectId == projectId && m.EmployeeId == me && LeadRoles.Contains(m.Role));
    }

    public async Task EnsureCanLeadAsync(long projectId)
    {
        if (!await CanLeadAsync(projectId)) throw new ForbiddenException("Only the project's manager, tech lead or mentor can do this.");
    }

    public async Task<Project> CreateAsync(Project p)
    {
        user.Require("Projects.Create");
        p.Code = p.Code.Trim().ToUpperInvariant();
        if (await db.Set<Project>().AnyAsync(x => x.Code == p.Code)) throw new BusinessRuleException($"Project code {p.Code} is already used.");
        db.Set<Project>().Add(p);
        await db.SaveChangesAsync();
        foreach (var (emp, role) in new[] { (p.ProjectManagerId, ProjectRole.Manager), (p.TechLeadId, ProjectRole.TechLead) })
            if (emp is { } e) await AddMemberAsync(p.Id, e, role, 100, false);
        return p;
    }

    public async Task AddMemberAsync(long projectId, long employeeId, ProjectRole role, int allocation, bool billable)
    {
        await EnsureCanLeadAsync(projectId);
        var existing = await db.Set<ProjectMember>().SingleOrDefaultAsync(m => m.ProjectId == projectId && m.EmployeeId == employeeId);
        if (existing is not null) { existing.Role = role; existing.AllocationPercent = allocation; existing.Billable = billable; }
        else db.Set<ProjectMember>().Add(new ProjectMember { ProjectId = projectId, EmployeeId = employeeId, Role = role, AllocationPercent = allocation, Billable = billable, FromDate = clock.Today });
        await db.SaveChangesAsync();
        var project = await db.FindOrThrow<Project>(projectId);
        await notifier.NotifyEmployeeAsync(employeeId, $"You were added to {project.Name} as {role}", $"/Projects/Details/{projectId}");
    }

    public async Task RemoveMemberAsync(long projectId, long memberId)
    {
        await EnsureCanLeadAsync(projectId);
        var m = await db.Set<ProjectMember>().SingleAsync(x => x.Id == memberId && x.ProjectId == projectId);
        m.IsDeleted = true;
        m.ToDate = clock.Today;
        await db.SaveChangesAsync();
    }

    public IQueryable<WorkItem> VisibleItems() => db.Set<WorkItem>().Where(w => Visible().Any(p => p.Id == w.ProjectId));

    public async Task<WorkItem> CreateItemAsync(WorkItem w, bool notify = true)
    {
        var project = await GetVisibleAsync(w.ProjectId);
        var lead = await CanLeadAsync(w.ProjectId);
        if (!lead && w.AssigneeId is not null && w.AssigneeId != user.EmployeeId)
            throw new ForbiddenException("Only the project's manager, tech lead or mentor can assign tasks to other people.");
        if (w.AssigneeId is { } a && !project.Members.Any(m => m.EmployeeId == a) && project.ProjectManagerId != a && project.TechLeadId != a)
            throw new BusinessRuleException("The assignee must be a member of the project.");
        w.Key = await numbers.NextAsync(project.Code, yearly: false, digits: 3);
        w.ReporterId = user.EmployeeId;
        if (w.AssigneeId is not null && w.Status == WorkItemStatus.New) w.Status = WorkItemStatus.Assigned;
        db.Set<WorkItem>().Add(w);
        await db.SaveChangesAsync();
        if (notify && w.AssigneeId is { } who && who != user.EmployeeId)
            await notifier.NotifyEmployeeAsync(who, $"New task {w.Key}: {w.Title}", $"/WorkItems/Details/{w.Id}");
        return w;
    }

    public async Task<WorkItem> GetItemAsync(long id)
        => await VisibleItems().Include(w => w.Project).Include(w => w.Assignee).SingleOrDefaultAsync(w => w.Id == id)
           ?? throw new ForbiddenException("This task does not exist or you cannot see it.");

    public async Task UpdateItemAsync(WorkItem input)
    {
        var w = await GetItemAsync(input.Id);
        var lead = await CanLeadAsync(w.ProjectId);
        if (!lead && w.AssigneeId != user.EmployeeId) throw new ForbiddenException("Only the assignee or the project lead can edit this task.");
        if (!lead && input.AssigneeId != w.AssigneeId) throw new ForbiddenException("Only the project lead can reassign a task.");
        var reassigned = input.AssigneeId != w.AssigneeId;
        w.Title = input.Title; w.Description = input.Description; w.AcceptanceCriteria = input.AcceptanceCriteria; w.Type = input.Type;
        w.Priority = input.Priority; w.StartDate = input.StartDate; w.DueDate = input.DueDate; w.EstimatedHours = input.EstimatedHours;
        w.AssigneeId = input.AssigneeId; w.ParentId = input.ParentId; w.SprintId = input.SprintId; w.MilestoneId = input.MilestoneId;
        if (lead) w.ReviewStatus = input.ReviewStatus;
        await db.SaveChangesAsync();
        if (reassigned && w.AssigneeId is { } who) await notifier.NotifyEmployeeAsync(who, $"Task {w.Key} was assigned to you", $"/WorkItems/Details/{w.Id}");
    }

    public async Task MoveAsync(long id, WorkItemStatus to)
    {
        var w = await GetItemAsync(id);
        var lead = await CanLeadAsync(w.ProjectId);
        if (!lead && w.AssigneeId != user.EmployeeId) throw new ForbiddenException("Only the assignee or the project lead can change this task's status.");
        if (!lead && to == WorkItemStatus.Completed && w.ReviewStatus != ReviewStatus.Approved && w.Type != WorkItemType.Subtask)
            throw new BusinessRuleException("A task is marked Completed by the reviewer after code review; move it to Code Review or QA instead.");
        w.MoveTo(to, clock.UtcNow);
        await db.SaveChangesAsync();
    }

    public async Task CommentAsync(long workItemId, string body)
    {
        var w = await GetItemAsync(workItemId);
        if (string.IsNullOrWhiteSpace(body)) throw new BusinessRuleException("Write a comment first.");
        db.Set<WorkItemComment>().Add(new WorkItemComment { WorkItemId = w.Id, AuthorEmployeeId = user.EmployeeId, Body = body.Trim() });
        await db.SaveChangesAsync();
        if (w.AssigneeId is { } a && a != user.EmployeeId) await notifier.NotifyEmployeeAsync(a, $"New comment on {w.Key}", $"/WorkItems/Details/{w.Id}");
    }
}
