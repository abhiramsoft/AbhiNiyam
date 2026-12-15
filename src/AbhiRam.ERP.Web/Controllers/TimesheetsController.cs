using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class TimesheetVm
{
    public TimesheetWeek Week { get; init; } = null!;
    public DateOnly Today { get; init; }
    public List<Project> Projects { get; init; } = [];
    public List<WorkItem> Tasks { get; init; } = [];
    public long? PreselectTask { get; init; }
    public bool IsMine { get; init; }
    public string? EmployeeName { get; init; }
    public IEnumerable<DateOnly> Days => Enumerable.Range(0, 7).Select(i => Week.WeekStart.AddDays(i));
}

public class TimesheetsController(IAppDbContext db, TimesheetService timesheets, IClock clock) : ErpController
{
    public async Task<IActionResult> Index(DateOnly? week, long? task, long? employeeId)
    {
        var me = Me.EmployeeId;
        var who = employeeId ?? me;
        if (who is null) { Fail("Your login is not linked to an employee record, so there is no timesheet to show."); return Redirect("/"); }
        var day = week ?? clock.Today;
        var w = await timesheets.GetWeekAsync(who.Value, day);
        var memberOf = db.Set<ProjectMember>().Where(m => m.EmployeeId == who).Select(m => m.ProjectId);
        var projs = await db.Set<Project>().Where(p => (memberOf.Contains(p.Id) || p.ProjectManagerId == who || p.TechLeadId == who) && p.Status != ProjectStatus.Cancelled).OrderBy(p => p.Name).ToListAsync();
        var ids = projs.Select(p => p.Id).ToList();
        var tasks = await db.Set<WorkItem>().Where(x => ids.Contains(x.ProjectId) && (x.AssigneeId == who || x.Id == task) && x.Status != WorkItemStatus.Cancelled && (x.Status != WorkItemStatus.Completed || x.Id == task))
            .OrderBy(x => x.Key).ToListAsync();
        var emp = await db.Set<Employee>().FindAsync(who.Value);
        return View(new TimesheetVm { Week = w, Today = clock.Today, Projects = projs, Tasks = tasks, PreselectTask = task, IsMine = who == me, EmployeeName = emp?.FullName });
    }

    [HttpPost]
    public Task<IActionResult> Add(DateOnly date, long projectId, long? workItemId, decimal hours, bool billable, string? notes) =>
        Try(() => timesheets.AddEntryAsync(date, projectId, workItemId, hours, billable, notes), () => Redirect($"/Timesheets?week={date:yyyy-MM-dd}"), $"{hours:0.##} h logged on {date:ddd dd MMM}.");

    [HttpPost]
    public Task<IActionResult> Delete(long id, DateOnly week) =>
        Try(() => timesheets.DeleteEntryAsync(id), () => Redirect($"/Timesheets?week={week:yyyy-MM-dd}"), "Entry removed.");

    [HttpPost]
    public Task<IActionResult> Submit(DateOnly week) =>
        Try(() => timesheets.SubmitAsync(week), () => Redirect($"/Timesheets?week={week:yyyy-MM-dd}"), "Timesheet submitted for approval.");

    public async Task<IActionResult> Approvals() => View(await timesheets.PendingAsync());

    [HttpPost]
    public Task<IActionResult> Decide(long id, bool approve, string? comment) =>
        Try(() => timesheets.DecideAsync(id, approve, comment), () => RedirectToAction(nameof(Approvals)), approve ? "Timesheet approved." : "Timesheet returned to the employee.");
}
