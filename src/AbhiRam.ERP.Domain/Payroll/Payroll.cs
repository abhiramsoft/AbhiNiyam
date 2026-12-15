using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;

namespace AbhiRam.ERP.Domain.Payroll;

/// <summary>Monthly gross pay of a salaried employee from a date. Interns are paid from their Internship stipend instead.</summary>
public class EmployeeSalary : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Employee"), ListColumn] public long EmployeeId { get; set; }
    [Display(Name = "Effective from"), ListColumn] public DateOnly EffectiveFrom { get; set; }
    [Display(Name = "Monthly gross"), ListColumn, Sensitive] public decimal MonthlyGross { get; set; }
    [Required, StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
    [Multiline, StringLength(2000), Display(Name = "Components (basic, HRA, allowances)"), Sensitive] public string? Components { get; set; }
    public string DisplayName => $"Salary from {EffectiveFrom:dd MMM yyyy}";
}

/// <summary>A configurable deduction or contribution (PF, ESI, PT, TDS...). Rates are data, never code.</summary>
public class StatutoryRule : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(50), ListColumn] public string Name { get; set; } = "";
    [Display(Name = "Percent of gross"), ListColumn] public decimal? Percent { get; set; }
    [Display(Name = "Fixed amount per month"), ListColumn] public decimal? FixedAmount { get; set; }
    [Display(Name = "Applies when gross at least")] public decimal? MinGross { get; set; }
    [Display(Name = "Applies when gross at most")] public decimal? MaxGross { get; set; }
    [Display(Name = "Applies to interns"), ListColumn] public bool AppliesToInterns { get; set; }
    [Display(Name = "Effective from"), ListColumn] public DateOnly EffectiveFrom { get; set; }
    [Display(Name = "Effective to")] public DateOnly? EffectiveTo { get; set; }
    [ListColumn] public bool Enabled { get; set; }
    public string DisplayName => Name;

    public bool AppliesTo(decimal gross, bool isIntern, DateOnly month) =>
        Enabled && (!isIntern || AppliesToInterns) && month >= EffectiveFrom && (EffectiveTo is null || month <= EffectiveTo)
        && (MinGross is null || gross >= MinGross) && (MaxGross is null || gross <= MaxGross);

    public decimal Amount(decimal gross) => Math.Round((Percent ?? 0) * gross / 100m + (FixedAmount ?? 0), 2, MidpointRounding.AwayFromZero);
}

public enum PayrollRunStatus { Draft = 0, Submitted = 1, Approved = 2, Paid = 3, Rejected = 4 }

public class PayrollRun : CompanyEntity
{
    /// <summary>First day of the month being paid.</summary>
    public DateOnly Month { get; set; }
    public PayrollRunStatus Status { get; set; }
    public string? SubmittedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    [StringLength(500)] public string? Comment { get; set; }
    public List<PayrollRunLine> Lines { get; set; } = [];
    public decimal TotalNet => Lines.Sum(l => l.NetPay);
}

public enum PaymentStatus { Pending = 0, Paid = 1, [Display(Name = "On hold")] OnHold = 2 }

public class PayrollRunLine : CompanyEntity
{
    public long PayrollRunId { get; set; }
    public long EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public bool IsStipend { get; set; }
    public decimal MonthlyAmount { get; set; }
    public int PayableDays { get; set; }
    public int DaysInMonth { get; set; }
    public decimal GrossPay { get; set; }
    public decimal Deductions { get; set; }
    [StringLength(1000)] public string? DeductionDetail { get; set; }
    public decimal Adjustment { get; set; }
    [StringLength(300)] public string? AdjustmentReason { get; set; }
    public decimal NetPay => GrossPay - Deductions + Adjustment;
    [StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
    public int AttendanceDays { get; set; }
    public decimal ApprovedHours { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DateOnly? PaidOn { get; set; }
    [StringLength(100)] public string? BankReference { get; set; }
    public long? JournalEntryId { get; set; }
    public long? ProjectId { get; set; }
}

public static class PayCalculator
{
    /// <summary>Days of <paramref name="month"/> that fall between start and end (inclusive).</summary>
    public static int PayableDays(DateOnly month, DateOnly start, DateOnly? end)
    {
        var first = new DateOnly(month.Year, month.Month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        var from = start > first ? start : first;
        var to = end is { } e && e < last ? e : last;
        return to < from ? 0 : to.DayNumber - from.DayNumber + 1;
    }

    /// <summary>Monthly amount pro-rated by calendar days, or the full amount for any part month when proration is off.</summary>
    public static decimal Gross(decimal monthly, int payableDays, int daysInMonth, bool prorate)
    {
        if (payableDays <= 0) return 0;
        if (!prorate || payableDays >= daysInMonth) return monthly;
        return Math.Round(monthly * payableDays / daysInMonth, 0, MidpointRounding.AwayFromZero);
    }
}
