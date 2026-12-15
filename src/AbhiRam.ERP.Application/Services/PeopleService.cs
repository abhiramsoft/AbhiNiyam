using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

/// <summary>Employee codes, onboarding, attendance, leave and offers.</summary>
public sealed class PeopleService(IAppDbContext db, ICurrentUser user, IClock clock, NumberingService numbers, INotifier notifier)
{
    public Task<string> NextEmployeeCodeAsync(long? companyId = null) => numbers.NextAsync("ARS", yearly: false, digits: 4, companyId: companyId);

    public async Task<int> CreateStandardOnboardingAsync(long employeeId, long? mentorEmployeeId, DateOnly startDate)
    {
        user.Require("HR.Edit");
        if (await db.Set<OnboardingItem>().AnyAsync(o => o.EmployeeId == employeeId))
            throw new BusinessRuleException("This person already has an onboarding checklist.");
        var order = 1;
        foreach (var title in OnboardingItem.StandardChecklist)
        {
            db.Set<OnboardingItem>().Add(new OnboardingItem
            {
                EmployeeId = employeeId, SortOrder = order, Title = title, DueDate = startDate.AddDays(order <= 6 ? 0 : 2),
                OwnerEmployeeId = title is "Mentor assignment" or "First task assignment" or "Product architecture introduction" ? mentorEmployeeId : null,
            });
            order++;
        }
        await db.SaveChangesAsync();
        return OnboardingItem.StandardChecklist.Length;
    }

    public async Task CompleteOnboardingItemAsync(long itemId, bool done)
    {
        var item = await db.FindOrThrow<OnboardingItem>(itemId);
        if (!user.Has("HR.Edit") && item.OwnerEmployeeId != user.EmployeeId) throw new ForbiddenException();
        item.CompletedOn = done ? clock.Today : null;
        await db.SaveChangesAsync();
        var open = await db.Set<OnboardingItem>().CountAsync(o => o.EmployeeId == item.EmployeeId && o.CompletedOn == null);
        if (open == 0)
        {
            var emp = await db.FindOrThrow<Employee>(item.EmployeeId);
            if (emp.EmploymentStatus == EmploymentStatus.Onboarding) emp.EmploymentStatus = EmploymentStatus.Active;
            var internship = await db.Set<Internship>().FirstOrDefaultAsync(i => i.EmployeeId == emp.Id && i.Status == InternshipStatus.Onboarding);
            if (internship is not null) internship.Status = InternshipStatus.Active;
            await db.SaveChangesAsync();
        }
    }

    public async Task<AttendanceDay?> TodayAsync()
    {
        var me = user.EmployeeId;
        return me is null ? null : await db.Set<AttendanceDay>().SingleOrDefaultAsync(a => a.EmployeeId == me && a.Date == clock.Today);
    }

    public async Task CheckInAsync(AttendanceStatus status)
    {
        var me = user.RequireEmployee();
        if (await TodayAsync() is not null) throw new BusinessRuleException("You have already checked in today.");
        db.Set<AttendanceDay>().Add(new AttendanceDay { EmployeeId = me, Date = clock.Today, CheckInUtc = clock.UtcNow, Status = status });
        await db.SaveChangesAsync();
    }

    public async Task CheckOutAsync()
    {
        var day = await TodayAsync() ?? throw new BusinessRuleException("Check in first.");
        if (day.CheckOutUtc is not null) throw new BusinessRuleException("You have already checked out today.");
        day.CheckOutUtc = clock.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task<List<(LeaveType Type, decimal Entitled, decimal Used, decimal Pending)>> BalancesAsync(long employeeId, DateOnly fyStart)
    {
        var emp = await db.FindOrThrow<Employee>(employeeId);
        var types = await db.Set<LeaveType>().Where(t => emp.EmploymentType != EmploymentType.Intern || t.AppliesToInterns).ToListAsync();
        var fyEnd = fyStart.AddYears(1).AddDays(-1);
        var requests = await db.Set<LeaveRequest>().Where(r => r.EmployeeId == employeeId && r.FromDate >= fyStart && r.FromDate <= fyEnd).ToListAsync();
        return types.Select(t => (t, t.AnnualDays,
            requests.Where(r => r.LeaveTypeId == t.Id && r.Status == ApprovalStatus.Approved).Sum(r => r.Days),
            requests.Where(r => r.LeaveTypeId == t.Id && r.Status == ApprovalStatus.Submitted).Sum(r => r.Days))).ToList();
    }

    public async Task<LeaveRequest> ApplyLeaveAsync(LeaveRequest r, DateOnly fyStart)
    {
        r.EmployeeId = user.RequireEmployee();
        if (r.ToDate < r.FromDate) throw new BusinessRuleException("The end date is before the start date.");
        if (r.HalfDay && r.ToDate != r.FromDate) throw new BusinessRuleException("A half day must start and end on the same date.");
        if (await db.Set<LeaveRequest>().AnyAsync(x => x.EmployeeId == r.EmployeeId && x.Status != ApprovalStatus.Rejected && x.Status != ApprovalStatus.Cancelled && x.FromDate <= r.ToDate && x.ToDate >= r.FromDate))
            throw new BusinessRuleException("You already have leave on some of these dates.");
        var balance = (await BalancesAsync(r.EmployeeId, fyStart)).FirstOrDefault(b => b.Type.Id == r.LeaveTypeId);
        if (balance.Type is null) throw new BusinessRuleException("That leave type does not apply to you.");
        if (balance.Type.AnnualDays > 0 && balance.Used + balance.Pending + r.Days > balance.Entitled)
            throw new BusinessRuleException($"Only {balance.Entitled - balance.Used - balance.Pending} days of {balance.Type.Name} are left this year.");
        r.Status = ApprovalStatus.Submitted;
        db.Set<LeaveRequest>().Add(r);
        await db.SaveChangesAsync();
        var emp = await db.FindOrThrow<Employee>(r.EmployeeId);
        if (emp.ReportingManagerId is { } mgr) await notifier.NotifyEmployeeAsync(mgr, $"Leave request from {emp.FullName}", "/Leave/Approvals");
        else await notifier.NotifyPermissionAsync("Attendance.Approve", $"Leave request from {emp.FullName}", "/Leave/Approvals", user.UserId);
        return r;
    }

    public IQueryable<LeaveRequest> PendingLeave()
    {
        var q = db.Set<LeaveRequest>().Where(r => r.Status == ApprovalStatus.Submitted && r.EmployeeId != user.EmployeeId);
        if (user.Has("Attendance.Approve")) return q;
        var me = user.EmployeeId ?? -1;
        return q.Where(r => db.Set<Employee>().Any(e => e.Id == r.EmployeeId && e.ReportingManagerId == me));
    }

    public async Task DecideLeaveAsync(long id, bool approve, string? comment)
    {
        var r = await PendingLeave().SingleOrDefaultAsync(x => x.Id == id) ?? throw new ForbiddenException("This request is not waiting for your decision.");
        r.Status = approve ? ApprovalStatus.Approved : ApprovalStatus.Rejected;
        r.DecidedBy = user.UserName;
        r.DecisionComment = comment;
        if (approve)
            for (var d = r.FromDate; d <= r.ToDate; d = d.AddDays(1))
                if (!await db.Set<AttendanceDay>().AnyAsync(a => a.EmployeeId == r.EmployeeId && a.Date == d))
                    db.Set<AttendanceDay>().Add(new AttendanceDay { EmployeeId = r.EmployeeId, Date = d, Status = r.HalfDay ? AttendanceStatus.HalfDay : AttendanceStatus.OnLeave });
        await db.SaveChangesAsync();
        await notifier.NotifyEmployeeAsync(r.EmployeeId, $"Leave {r.FromDate:dd MMM} to {r.ToDate:dd MMM} {(approve ? "approved" : "rejected")}", "/Leave");
    }

    public async Task CancelLeaveAsync(long id)
    {
        var r = await db.Set<LeaveRequest>().SingleOrDefaultAsync(x => x.Id == id && x.EmployeeId == user.EmployeeId) ?? throw new ForbiddenException();
        if (r.Status != ApprovalStatus.Submitted) throw new BusinessRuleException("Only pending requests can be cancelled.");
        r.Status = ApprovalStatus.Cancelled;
        await db.SaveChangesAsync();
    }
}
