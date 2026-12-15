using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

public sealed class TimesheetService(IAppDbContext db, ICurrentUser user, IClock clock, ProjectService projects, INotifier notifier)
{
    public async Task<TimesheetWeek> GetWeekAsync(long employeeId, DateOnly anyDay)
    {
        if (employeeId != user.EmployeeId && !user.Has("Timesheets.View")) throw new ForbiddenException();
        var start = TimesheetWeek.WeekStartOf(anyDay);
        return await db.Set<TimesheetWeek>().Include(w => w.Entries).ThenInclude(e => e.Project).Include(w => w.Entries).ThenInclude(e => e.WorkItem)
                   .SingleOrDefaultAsync(w => w.EmployeeId == employeeId && w.WeekStart == start)
               ?? new TimesheetWeek { EmployeeId = employeeId, WeekStart = start };
    }

    public async Task AddEntryAsync(DateOnly date, long projectId, long? workItemId, decimal hours, bool billable, string? notes)
    {
        var me = user.RequireEmployee();
        var employee = await db.FindOrThrow<Employee>(me);
        await projects.GetVisibleAsync(projectId);
        if (!await db.Set<ProjectMember>().AnyAsync(m => m.ProjectId == projectId && m.EmployeeId == me)
            && !await db.Set<Project>().AnyAsync(p => p.Id == projectId && (p.ProjectManagerId == me || p.TechLeadId == me)))
            throw new BusinessRuleException("You can log time only on projects you are a member of.");
        WorkItem? item = null;
        if (workItemId is { } wid)
        {
            item = await db.Set<WorkItem>().SingleOrDefaultAsync(w => w.Id == wid && w.ProjectId == projectId)
                   ?? throw new BusinessRuleException("That task does not belong to the chosen project.");
        }
        var week = await GetWeekAsync(me, date);
        if (!week.IsEditable) throw new BusinessRuleException("This week has been submitted. Ask your approver to return it if you need to change it.");
        var already = await db.Set<TimesheetEntry>().Where(e => e.EmployeeId == me && e.Date == date).SumAsync(e => (decimal?)e.Hours) ?? 0;
        TimesheetRules.Validate(date, hours, employee.JoiningDate, clock.Today, already);
        if (week.Id == 0) db.Set<TimesheetWeek>().Add(week);
        week.Entries.Add(new TimesheetEntry { EmployeeId = me, ProjectId = projectId, WorkItemId = workItemId, Date = date, Hours = hours, Billable = billable, Notes = notes });
        if (item is not null) item.ActualHours += hours;
        await db.SaveChangesAsync();
    }

    public async Task DeleteEntryAsync(long entryId)
    {
        var me = user.RequireEmployee();
        var entry = await db.Set<TimesheetEntry>().Include(e => e.Week).SingleOrDefaultAsync(e => e.Id == entryId && e.EmployeeId == me)
                    ?? throw new ForbiddenException();
        if (!entry.Week!.IsEditable) throw new BusinessRuleException("This week has been submitted and can no longer be changed.");
        if (entry.WorkItemId is { } wid && await db.Set<WorkItem>().FindAsync(wid) is { } item) item.ActualHours = Math.Max(0, item.ActualHours - entry.Hours);
        entry.IsDeleted = true;
        await db.SaveChangesAsync();
    }

    public async Task SubmitAsync(DateOnly weekStart)
    {
        var me = user.RequireEmployee();
        var week = await db.Set<TimesheetWeek>().Include(w => w.Entries).SingleOrDefaultAsync(w => w.EmployeeId == me && w.WeekStart == weekStart)
                   ?? throw new BusinessRuleException("There is no time logged for this week.");
        if (!week.IsEditable) throw new BusinessRuleException("This week is already submitted.");
        if (week.Entries.Count == 0) throw new BusinessRuleException("Log at least one entry before submitting.");
        week.Status = ApprovalStatus.Submitted;
        week.SubmittedAtUtc = clock.UtcNow;
        week.DecisionComment = null;
        await db.SaveChangesAsync();
        await notifier.NotifyPermissionAsync("Timesheets.Approve", $"Timesheet submitted for week of {weekStart:dd MMM}", "/Timesheets/Approvals", user.UserId);
    }

    /// <summary>Weeks waiting for this approver: everyone's with Timesheets.Approve, otherwise those touching projects they lead.</summary>
    public async Task<List<TimesheetWeek>> PendingAsync()
    {
        var q = db.Set<TimesheetWeek>().Include(w => w.Employee).Include(w => w.Entries).ThenInclude(e => e.Project)
            .Where(w => w.Status == ApprovalStatus.Submitted);
        if (!user.Has("Timesheets.Approve"))
        {
            var me = user.EmployeeId ?? -1;
            var led = db.Set<Project>().Where(p => p.ProjectManagerId == me || p.TechLeadId == me).Select(p => p.Id)
                .Union(db.Set<ProjectMember>().Where(m => m.EmployeeId == me && (m.Role == ProjectRole.Manager || m.Role == ProjectRole.TechLead || m.Role == ProjectRole.Mentor)).Select(m => m.ProjectId));
            q = q.Where(w => w.Entries.Any(e => led.Contains(e.ProjectId)));
        }
        var list = await q.OrderBy(w => w.WeekStart).ToListAsync();
        return list.Where(w => w.Employee?.UserId != user.UserId).ToList();
    }

    public async Task DecideAsync(long weekId, bool approve, string? comment)
    {
        var pending = await PendingAsync();
        var week = pending.SingleOrDefault(w => w.Id == weekId) ?? throw new ForbiddenException("This timesheet is not waiting for your approval.");
        MakerChecker.EnsureDifferent(week.Employee?.UserId, user.UserId);
        if (!approve && string.IsNullOrWhiteSpace(comment)) throw new BusinessRuleException("Say why the timesheet is being returned.");
        week.Status = approve ? ApprovalStatus.Approved : ApprovalStatus.Rejected;
        week.DecidedBy = user.UserName;
        week.DecidedAtUtc = clock.UtcNow;
        week.DecisionComment = comment;
        await db.SaveChangesAsync();
        await notifier.NotifyEmployeeAsync(week.EmployeeId, approve ? $"Timesheet for {week.WeekStart:dd MMM} approved" : $"Timesheet for {week.WeekStart:dd MMM} returned: {comment}", $"/Timesheets?week={week.WeekStart:yyyy-MM-dd}");
    }
}
