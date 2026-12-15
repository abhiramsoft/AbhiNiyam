using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Payroll;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class Employee360Vm
{
    public Employee Employee { get; init; } = null!;
    public bool ShowSensitive { get; init; }
    public string? Department, Designation, Manager, Location;
    public Internship? Internship { get; init; }
    public string? Mentor, AllocatedProject;
    public List<OnboardingItem> Onboarding { get; init; } = [];
    public List<ProjectMember> Projects { get; init; } = [];
    public List<WorkItem> OpenTasks { get; init; } = [];
    public decimal HoursThisMonth { get; init; }
    public List<AttendanceDay> Attendance { get; init; } = [];
    public List<LeaveRequest> Leave { get; init; } = [];
    public List<PerformanceReview> Reviews { get; init; } = [];
    public List<PayrollRunLine> Pay { get; init; } = [];
    public EmployeeSalary? Salary { get; init; }
}

public sealed class OrgNode { public Employee Employee { get; init; } = null!; public string? Designation { get; init; } public List<OrgNode> Reports { get; } = []; }

public class PeopleController(IAppDbContext db, PeopleService people, IClock clock) : ErpController
{
    [HttpGet("/Employees/{id:long}")]
    public async Task<IActionResult> Employee(long id)
    {
        if (id != Me.EmployeeId) Require("HR.View");
        var e = await db.FindOrThrow<Employee>(id);
        var sensitive = Me.Has("HRSensitive.View") || id == Me.EmployeeId;
        if (sensitive && id != Me.EmployeeId)
        {
            db.Set<DataAccessLog>().Add(new DataAccessLog { UserId = Me.UserId ?? "", AtUtc = clock.UtcNow, EntityType = nameof(Domain.HR.Employee), EntityId = id.ToString(), Fields = "360 view: PAN, bank, DOB, address, salary" });
            await db.SaveChangesAsync();
        }
        var monthStart = new DateOnly(clock.Today.Year, clock.Today.Month, 1);
        var internship = await db.Set<Internship>().Where(i => i.EmployeeId == id).OrderByDescending(i => i.StartDate).FirstOrDefaultAsync();
        async Task<string?> Name<T>(long? key) where T : Entity, IHasDisplayName => key is { } k ? (await db.Set<T>().FindAsync(k))?.DisplayName : null;
        return View("Employee360", new Employee360Vm
        {
            Employee = e, ShowSensitive = sensitive,
            Department = await Name<Department>(e.DepartmentId), Designation = await Name<Designation>(e.DesignationId), Manager = (await db.Set<Employee>().FindAsync(e.ReportingManagerId ?? 0))?.FullName,
            Location = await Name<Location>(e.LocationId), Internship = internship,
            Mentor = (await db.Set<Employee>().FindAsync(internship?.MentorEmployeeId ?? 0))?.FullName, AllocatedProject = await Name<Project>(internship?.AllocatedProjectId),
            Onboarding = await db.Set<OnboardingItem>().Where(o => o.EmployeeId == id).OrderBy(o => o.SortOrder).ToListAsync(),
            Projects = await db.Set<ProjectMember>().Include(m => m.Project).Where(m => m.EmployeeId == id).ToListAsync(),
            OpenTasks = await db.Set<WorkItem>().Include(w => w.Project).Where(w => w.AssigneeId == id && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled).OrderBy(w => w.DueDate).Take(10).ToListAsync(),
            HoursThisMonth = await db.Set<TimesheetEntry>().Where(t => t.EmployeeId == id && t.Date >= monthStart).SumAsync(t => (decimal?)t.Hours) ?? 0,
            Attendance = await db.Set<AttendanceDay>().Where(a => a.EmployeeId == id && a.Date >= monthStart).OrderBy(a => a.Date).ToListAsync(),
            Leave = await db.Set<LeaveRequest>().Where(l => l.EmployeeId == id).OrderByDescending(l => l.FromDate).Take(10).ToListAsync(),
            Reviews = await db.Set<PerformanceReview>().Where(r => r.EmployeeId == id).OrderByDescending(r => r.CreatedAtUtc).Take(10).ToListAsync(),
            Pay = sensitive && (Me.Has("Payroll.View") || id == Me.EmployeeId) ? await db.Set<PayrollRunLine>().Where(l => l.EmployeeId == id).OrderByDescending(l => l.Id).Take(12).ToListAsync() : [],
            Salary = sensitive ? await db.Set<EmployeeSalary>().Where(s => s.EmployeeId == id).OrderByDescending(s => s.EffectiveFrom).FirstOrDefaultAsync() : null,
        });
    }

    [HttpGet("/Organization/Chart")]
    public async Task<IActionResult> Chart()
    {
        Require("Organization.View");
        var emps = await db.Set<Employee>().Where(e => e.EmploymentStatus != EmploymentStatus.Exited).OrderBy(e => e.EmploymentType).ThenBy(e => e.FirstName).ToListAsync();
        var desig = await db.Set<Designation>().ToDictionaryAsync(d => d.Id, d => d.DisplayName);
        var nodes = emps.ToDictionary(e => e.Id, e => new OrgNode { Employee = e, Designation = e.DesignationId is { } d ? desig.GetValueOrDefault(d) : EntityMeta.Format(e.EmploymentType) });
        var roots = new List<OrgNode>();
        foreach (var n in nodes.Values)
            if (n.Employee.ReportingManagerId is { } m && nodes.TryGetValue(m, out var parent) && m != n.Employee.Id) parent.Reports.Add(n); else roots.Add(n);
        return View("OrgChart", roots);
    }

    [HttpGet("/Onboarding")]
    public async Task<IActionResult> Onboarding()
    {
        Require("HR.View");
        var items = await db.Set<OnboardingItem>().ToListAsync();
        var ids = items.Select(i => i.EmployeeId).Distinct().ToList();
        var emps = await db.Set<Employee>().Where(e => ids.Contains(e.Id)).ToDictionaryAsync(e => e.Id);
        ViewBag.Employees = emps;
        return View("Onboarding", items.GroupBy(i => i.EmployeeId).OrderBy(g => g.All(i => i.CompletedOn != null)).ThenBy(g => emps.GetValueOrDefault(g.Key)?.JoiningDate).ToList());
    }

    [HttpPost("/Onboarding/Toggle")]
    public Task<IActionResult> ToggleOnboarding(long id, bool done) => Try(() => people.CompleteOnboardingItemAsync(id, done), () => Redirect("/Onboarding"));

    [HttpPost("/Onboarding/Start")]
    public async Task<IActionResult> StartOnboarding(long employeeId, long? mentorId)
    {
        Require("HR.Edit");
        var e = await db.FindOrThrow<Employee>(employeeId);
        return await Try(() => people.CreateStandardOnboardingAsync(employeeId, mentorId, e.JoiningDate ?? clock.Today), () => Redirect("/Onboarding"), $"Onboarding checklist created for {e.FullName}.");
    }

    // Attendance ------------------------------------------------------------------------------------------
    [HttpGet("/Attendance")]
    public async Task<IActionResult> Attendance(DateOnly? month)
    {
        var m = month ?? new DateOnly(clock.Today.Year, clock.Today.Month, 1);
        var me = Me.EmployeeId ?? -1;
        ViewBag.Month = m; ViewBag.Today = await people.TodayAsync();
        ViewBag.Holidays = await db.Set<Holiday>().Where(h => h.HolidayDate >= m && h.HolidayDate < m.AddMonths(1)).ToListAsync();
        var mine = await db.Set<AttendanceDay>().Where(a => a.EmployeeId == me && a.Date >= m && a.Date < m.AddMonths(1)).ToListAsync();
        if (Me.Has("Attendance.View"))
        {
            var day = clock.Today;
            var emps = await db.Set<Employee>().Where(e => e.EmploymentStatus != EmploymentStatus.Exited && e.EmploymentStatus != EmploymentStatus.Offered).OrderBy(e => e.FirstName).ToListAsync();
            var days = await db.Set<AttendanceDay>().Where(a => a.Date == day).ToListAsync();
            ViewBag.Team = emps.Select(e => (Employee: e, Day: days.FirstOrDefault(a => a.EmployeeId == e.Id))).ToList();
        }
        return View("Attendance", mine);
    }

    [HttpPost("/Attendance/CheckIn")]
    public Task<IActionResult> CheckIn(AttendanceStatus status = AttendanceStatus.Present) => Try(() => people.CheckInAsync(status), () => BackOr(Redirect("/Attendance")), "Checked in. Have a good day.");

    [HttpPost("/Attendance/CheckOut")]
    public Task<IActionResult> CheckOut() => Try(() => people.CheckOutAsync(), () => BackOr(Redirect("/Attendance")), "Checked out.");

    // Leave --------------------------------------------------------------------------------------------------
    private async Task<DateOnly> FyStartAsync()
    {
        var c = await db.Set<Company>().FindAsync(Me.RequireCompany());
        return c?.FinancialYearStart(clock.Today) ?? new DateOnly(clock.Today.Month >= 4 ? clock.Today.Year : clock.Today.Year - 1, 4, 1);
    }

    [HttpGet("/Leave")]
    public async Task<IActionResult> Leave()
    {
        var me = Me.RequireEmployee();
        ViewBag.Balances = await people.BalancesAsync(me, await FyStartAsync());
        ViewBag.Types = await db.Set<LeaveType>().ToDictionaryAsync(t => t.Id, t => t.Name);
        return View("Leave", await db.Set<LeaveRequest>().Where(r => r.EmployeeId == me).OrderByDescending(r => r.FromDate).ToListAsync());
    }

    [HttpGet("/Leave/Apply")]
    public async Task<IActionResult> Apply()
    {
        var me = Me.RequireEmployee();
        ViewBag.Balances = await people.BalancesAsync(me, await FyStartAsync());
        return View("LeaveApply", new LeaveRequest { FromDate = clock.Today.AddDays(1), ToDate = clock.Today.AddDays(1) });
    }

    [HttpPost("/Leave/Apply")]
    public async Task<IActionResult> Apply(LeaveRequest r) =>
        await Try(async () => await people.ApplyLeaveAsync(r, await FyStartAsync()), () => Redirect("/Leave"), "Leave request sent for approval.", () => Redirect("/Leave/Apply"));

    [HttpPost("/Leave/Cancel")]
    public Task<IActionResult> Cancel(long id) => Try(() => people.CancelLeaveAsync(id), () => Redirect("/Leave"), "Request cancelled.");

    [HttpGet("/Leave/Approvals")]
    public async Task<IActionResult> LeaveApprovals()
    {
        var list = await people.PendingLeave().OrderBy(r => r.FromDate).ToListAsync();
        var ids = list.Select(r => r.EmployeeId).ToList();
        ViewBag.Names = await db.Set<Employee>().Where(e => ids.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.FullName);
        ViewBag.Types = await db.Set<LeaveType>().ToDictionaryAsync(t => t.Id, t => t.Name);
        return View("LeaveApprovals", list);
    }

    [HttpPost("/Leave/Decide")]
    public Task<IActionResult> Decide(long id, bool approve, string? comment) => Try(() => people.DecideLeaveAsync(id, approve, comment), () => Redirect("/Leave/Approvals"), approve ? "Leave approved." : "Leave rejected.");
}
