using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Payroll;
using AbhiRam.ERP.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

/// <summary>Monthly stipend and salary runs: draft → submitted → approved by someone else → paid line by line, each payment posted to the ledger.</summary>
public sealed class PayrollService(IAppDbContext db, ICurrentUser user, IClock clock, PostingService posting, INotifier notifier)
{
    public static DateOnly MonthStart(DateOnly d) => new(d.Year, d.Month, 1);

    public async Task<PayrollRun> GenerateAsync(DateOnly month)
    {
        user.Require("Payroll.Create");
        month = MonthStart(month);
        if (await db.Set<PayrollRun>().AnyAsync(r => r.Month == month && r.Status != PayrollRunStatus.Rejected))
            throw new BusinessRuleException($"A run for {month:MMMM yyyy} already exists.");
        var company = await db.Set<Company>().FindAsync(user.RequireCompany()) ?? throw new BusinessRuleException("Company missing.");
        var monthEnd = month.AddMonths(1).AddDays(-1);
        var daysInMonth = monthEnd.Day;
        var run = new PayrollRun { Month = month, Status = PayrollRunStatus.Draft };
        var rules = await db.Set<StatutoryRule>().Where(r => r.Enabled).ToListAsync();

        var internships = await db.Set<Internship>()
            .Where(i => i.Status != InternshipStatus.Offered && i.Status != InternshipStatus.Ended && i.StartDate <= monthEnd && (i.ActualEndDate == null || i.ActualEndDate >= month))
            .ToListAsync();
        foreach (var i in internships)
        {
            var days = PayCalculator.PayableDays(month, i.StartDate, i.ActualEndDate ?? i.PlannedEndDate);
            if (days == 0) continue;
            run.Lines.Add(await LineAsync(i.EmployeeId, true, i.StipendAmount, i.StipendCurrency, days, daysInMonth, company.ProrateStipend, month, monthEnd, rules, i.AllocatedProjectId));
        }

        var salaried = await db.Set<Employee>()
            .Where(e => e.EmploymentType != EmploymentType.Intern && e.EmploymentType != EmploymentType.Founder && e.JoiningDate != null && e.JoiningDate <= monthEnd && (e.ExitDate == null || e.ExitDate >= month))
            .ToListAsync();
        foreach (var e in salaried)
        {
            var salary = await db.Set<EmployeeSalary>().Where(s => s.EmployeeId == e.Id && s.EffectiveFrom <= monthEnd).OrderByDescending(s => s.EffectiveFrom).FirstOrDefaultAsync();
            if (salary is null) continue;
            var days = PayCalculator.PayableDays(month, e.JoiningDate!.Value, e.ExitDate);
            var project = await db.Set<ProjectMember>().Where(m => m.EmployeeId == e.Id).OrderByDescending(m => m.AllocationPercent).Select(m => (long?)m.ProjectId).FirstOrDefaultAsync();
            run.Lines.Add(await LineAsync(e.Id, false, salary.MonthlyGross, salary.Currency, days, daysInMonth, true, month, monthEnd, rules, project));
        }
        if (run.Lines.Count == 0) throw new BusinessRuleException($"Nobody is due stipend or salary for {month:MMMM yyyy}. Add internships or salaries first.");
        db.Set<PayrollRun>().Add(run);
        await db.SaveChangesAsync();
        return run;
    }

    private async Task<PayrollRunLine> LineAsync(long employeeId, bool stipend, decimal monthly, string currency, int days, int daysInMonth, bool prorate,
        DateOnly month, DateOnly monthEnd, List<StatutoryRule> rules, long? projectId)
    {
        var gross = PayCalculator.Gross(monthly, days, daysInMonth, prorate);
        var applicable = rules.Where(r => r.AppliesTo(gross, stipend, month)).ToList();
        var attendance = await db.Set<AttendanceDay>().CountAsync(a => a.EmployeeId == employeeId && a.Date >= month && a.Date <= monthEnd
            && (a.Status == AttendanceStatus.Present || a.Status == AttendanceStatus.WorkFromHome || a.Status == AttendanceStatus.HalfDay));
        var hours = await db.Set<TimesheetEntry>().Where(t => t.EmployeeId == employeeId && t.Date >= month && t.Date <= monthEnd && t.Week!.Status == ApprovalStatus.Approved)
            .SumAsync(t => (decimal?)t.Hours) ?? 0;
        return new PayrollRunLine
        {
            EmployeeId = employeeId, IsStipend = stipend, MonthlyAmount = monthly, PayableDays = days, DaysInMonth = daysInMonth, GrossPay = gross,
            Deductions = applicable.Sum(r => r.Amount(gross)), DeductionDetail = string.Join(", ", applicable.Select(r => $"{r.Name} {r.Amount(gross):N2}")),
            Currency = currency, AttendanceDays = attendance, ApprovedHours = hours, ProjectId = projectId,
        };
    }

    public async Task<PayrollRun> GetAsync(long id)
        => await db.Set<PayrollRun>().Include(r => r.Lines).ThenInclude(l => l.Employee).SingleOrDefaultAsync(r => r.Id == id)
           ?? throw new BusinessRuleException("Run not found.");

    public async Task AdjustAsync(long lineId, decimal adjustment, string? reason)
    {
        user.Require("Payroll.Edit");
        var line = await db.FindOrThrow<PayrollRunLine>(lineId);
        var run = await db.FindOrThrow<PayrollRun>(line.PayrollRunId);
        if (run.Status != PayrollRunStatus.Draft) throw new BusinessRuleException("Only draft runs can be adjusted.");
        if (adjustment != 0 && string.IsNullOrWhiteSpace(reason)) throw new BusinessRuleException("Give a reason for the adjustment.");
        line.Adjustment = adjustment;
        line.AdjustmentReason = reason;
        if (line.NetPay < 0) throw new BusinessRuleException("Net pay cannot be negative.");
        await db.SaveChangesAsync();
    }

    public async Task SubmitAsync(long runId)
    {
        user.Require("Payroll.Create");
        var run = await GetAsync(runId);
        if (run.Status != PayrollRunStatus.Draft) throw new BusinessRuleException("Only a draft run can be submitted.");
        run.Status = PayrollRunStatus.Submitted;
        run.SubmittedBy = user.UserId;
        await db.SaveChangesAsync();
        await notifier.NotifyPermissionAsync("Payroll.Approve", $"Payroll run for {run.Month:MMMM yyyy} needs approval", $"/Payroll/Run/{run.Id}", user.UserId);
    }

    public async Task DecideAsync(long runId, bool approve, string? comment)
    {
        user.Require("Payroll.Approve");
        var run = await GetAsync(runId);
        if (run.Status != PayrollRunStatus.Submitted) throw new BusinessRuleException("This run is not waiting for approval.");
        MakerChecker.EnsureDifferent(run.SubmittedBy, user.UserId);
        run.Status = approve ? PayrollRunStatus.Approved : PayrollRunStatus.Draft;
        run.ApprovedBy = approve ? user.UserId : null;
        run.ApprovedAtUtc = approve ? clock.UtcNow : null;
        run.Comment = comment;
        await db.SaveChangesAsync();
        await notifier.NotifyUserAsync(run.SubmittedBy, approve ? $"Payroll run {run.Month:MMM yyyy} approved" : $"Payroll run {run.Month:MMM yyyy} returned: {comment}", $"/Payroll/Run/{run.Id}");
    }

    /// <summary>Records a bank transfer made outside the ERP and posts Expense Dr / Deductions payable Cr / Bank Cr.</summary>
    public async Task MarkPaidAsync(long lineId, long bankAccountId, DateOnly paidOn, string reference)
    {
        user.Require("Payroll.Approve");
        if (string.IsNullOrWhiteSpace(reference)) throw new BusinessRuleException("Enter the bank transfer reference.");
        await using var tx = await db.BeginTransactionAsync();
        var line = await db.Set<PayrollRunLine>().Include(l => l.Employee).SingleAsync(l => l.Id == lineId);
        var run = await GetAsync(line.PayrollRunId);
        if (run.Status is not (PayrollRunStatus.Approved or PayrollRunStatus.Paid)) throw new BusinessRuleException("The run must be approved before paying.");
        if (line.PaymentStatus == PaymentStatus.Paid) throw new BusinessRuleException("Already paid.");
        var settings = await posting.SettingsAsync();
        var company = await posting.CompanyAsync();
        var bankLedger = await posting.BankLedgerAsync(bankAccountId);
        var lines = new List<JournalLine>
        {
            posting.Line(PostingService.Need(settings.PayrollExpenseAccountId, "Salaries and stipends expense"), line.Currency, company.BaseCurrency, line.GrossPay + Math.Max(0, line.Adjustment), 0, 1, paidOn, line.ProjectId, $"{(line.IsStipend ? "Stipend" : "Salary")} {run.Month:MMM yyyy} {line.Employee?.FullName}"),
            posting.Line(bankLedger, line.Currency, company.BaseCurrency, 0, line.NetPay, 1, paidOn, memo: reference),
        };
        if (line.Deductions > 0) lines.Add(posting.Line(PostingService.Need(settings.DeductionsPayableAccountId, "Statutory deductions payable"), line.Currency, company.BaseCurrency, 0, line.Deductions, 1, paidOn));
        if (line.Adjustment < 0) lines.Add(posting.Line(PostingService.Need(settings.PayrollExpenseAccountId, "Salaries and stipends expense"), line.Currency, company.BaseCurrency, 0, -line.Adjustment, 1, paidOn, line.ProjectId, "Adjustment"));
        var je = await posting.PostAsync(paidOn, $"{(line.IsStipend ? "Stipend" : "Salary")} {run.Month:MMMM yyyy}: {line.Employee?.FullName}", JournalSource.Payroll, line.Id, lines);
        await db.SaveChangesAsync();
        line.PaymentStatus = PaymentStatus.Paid;
        line.PaidOn = paidOn;
        line.BankReference = reference;
        line.JournalEntryId = je.Id;
        if (run.Lines.All(l => l.PaymentStatus == PaymentStatus.Paid)) run.Status = PayrollRunStatus.Paid;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        await notifier.NotifyEmployeeAsync(line.EmployeeId, $"Your {(line.IsStipend ? "stipend" : "salary")} for {run.Month:MMMM yyyy} was paid", "/Payroll/MyPayslips");
    }

    public async Task<List<(PayrollRun Run, PayrollRunLine Line)>> MyPayslipsAsync()
    {
        var me = user.RequireEmployee();
        var lines = await db.Set<PayrollRunLine>().Where(l => l.EmployeeId == me).ToListAsync();
        var runIds = lines.Select(l => l.PayrollRunId).ToList();
        var runs = await db.Set<PayrollRun>().Where(r => runIds.Contains(r.Id) && (r.Status == PayrollRunStatus.Approved || r.Status == PayrollRunStatus.Paid)).ToListAsync();
        return runs.SelectMany(r => lines.Where(l => l.PayrollRunId == r.Id).Select(l => (r, l))).OrderByDescending(x => x.r.Month).ToList();
    }
}
