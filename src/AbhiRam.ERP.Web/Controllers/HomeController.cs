using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using AbhiRam.ERP.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public class HomeController(IAppDbContext db, IClock clock, ReportService reports, WorkflowService workflow, PeopleService people, TimesheetService timesheets) : ErpController
{
    public async Task<IActionResult> Index()
    {
        var today = clock.Today;
        var hour = global::AbhiRam.ERP.Infrastructure.Identity.CompanyClock.ToLocal(clock.UtcNow).Hour;
        var vm = new HomeVm
        {
            Today = today,
            Greeting = hour < 12 ? "Good morning" : hour < 17 ? "Good afternoon" : "Good evening",
            CanSeeCompany = Me.Has("Reports.View") || Me.Has("Finance.View"),
        };
        if (Me.EmployeeId is { } empId)
        {
            vm.Me = await db.Set<Employee>().FindAsync(empId);
            vm.MyTasks = await db.Set<WorkItem>().Include(w => w.Project)
                .Where(w => w.AssigneeId == empId && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled)
                .OrderBy(w => w.DueDate == null).ThenBy(w => w.DueDate).ThenByDescending(w => w.Priority).Take(8).ToListAsync();
            var ws = TimesheetWeek.WeekStartOf(today);
            var week = await db.Set<TimesheetWeek>().Include(w => w.Entries).FirstOrDefaultAsync(w => w.EmployeeId == empId && w.WeekStart == ws);
            vm.MyHoursThisWeek = week?.Entries.Sum(e => e.Hours) ?? 0;
            vm.MyDays = Enumerable.Range(0, 7).Select(i => ws.AddDays(i)).Select(d => (d, week?.Entries.Where(e => e.Date == d).Sum(e => e.Hours) ?? 0m)).ToList();
            var lastWs = ws.AddDays(-7);
            vm.MyHoursLastWeek = await db.Set<TimesheetEntry>().Where(e => e.EmployeeId == empId && e.Date >= lastWs && e.Date < ws).SumAsync(e => (decimal?)e.Hours) ?? 0;
            var open = db.Set<WorkItem>().Where(w => w.AssigneeId == empId && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled);
            vm.MyOpenCount = await open.CountAsync();
            vm.MyOverdueCount = await open.CountAsync(w => w.DueDate < today);
            var monthStart = new DateOnly(today.Year, today.Month, 1);
            var m0 = monthStart.ToDateTime(TimeOnly.MinValue); var mPrev = monthStart.AddMonths(-1).ToDateTime(TimeOnly.MinValue);
            var done = db.Set<WorkItem>().Where(w => w.AssigneeId == empId && w.Status == WorkItemStatus.Completed && w.CompletedAtUtc != null);
            vm.MyDoneThisMonth = await done.CountAsync(w => w.CompletedAtUtc >= m0);
            vm.MyDoneLastMonth = await done.CountAsync(w => w.CompletedAtUtc >= mPrev && w.CompletedAtUtc < m0);
            vm.MyWeekStatus = week?.Status.ToString() ?? "Not started";
            vm.Attendance = await people.TodayAsync();
        }
        vm.Inbox = await WorkflowController.FullInboxAsync(db, Me, workflow, timesheets, people);
        vm.InboxCount = vm.Inbox.Count;
        if (vm.CanSeeCompany)
        {
            var start = new DateOnly(today.Year, today.Month, 1).AddMonths(-5);
            vm.Company = await reports.DashboardAsync(start, today);
        }
        return View(vm);
    }

    [AllowAnonymous, ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View("~/Views/Shared/Error.cshtml");
}
