using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;

namespace AbhiRam.ERP.Domain.Projects;

/// <summary>One person's week (Monday start). Entries can be changed only while Draft or Rejected.</summary>
public class TimesheetWeek : CompanyEntity
{
    public long EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateOnly WeekStart { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Draft;
    public DateTime? SubmittedAtUtc { get; set; }
    public string? DecidedBy { get; set; }
    public DateTime? DecidedAtUtc { get; set; }
    [StringLength(500)] public string? DecisionComment { get; set; }
    public List<TimesheetEntry> Entries { get; set; } = [];
    public bool IsEditable => Status is ApprovalStatus.Draft or ApprovalStatus.Rejected;

    public static DateOnly WeekStartOf(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
}

public class TimesheetEntry : CompanyEntity
{
    public long TimesheetWeekId { get; set; }
    public TimesheetWeek? Week { get; set; }
    public long EmployeeId { get; set; }
    public long ProjectId { get; set; }
    public Project? Project { get; set; }
    public long? WorkItemId { get; set; }
    public WorkItem? WorkItem { get; set; }
    public DateOnly Date { get; set; }
    [Range(0.25, 24)] public decimal Hours { get; set; }
    public bool Billable { get; set; }
    [StringLength(500)] public string? Notes { get; set; }
}

public static class TimesheetRules
{
    public const decimal MaxHoursPerDay = 24m;

    /// <summary>Validates one new entry against the person's joining date, today and hours already logged that day.</summary>
    public static void Validate(DateOnly date, decimal hours, DateOnly? joiningDate, DateOnly today, decimal hoursAlreadyThatDay)
    {
        if (hours <= 0) throw new BusinessRuleException("Hours must be more than zero.");
        if (hours % 0.25m != 0) throw new BusinessRuleException("Hours are logged in quarter-hour steps (0.25).");
        if (date > today) throw new BusinessRuleException("Time cannot be logged for a future date.");
        if (joiningDate is { } j && date < j) throw new BusinessRuleException($"Time cannot be logged before the joining date ({j:dd MMM yyyy}).");
        if (hoursAlreadyThatDay + hours > MaxHoursPerDay) throw new BusinessRuleException($"A day cannot have more than {MaxHoursPerDay} hours; {hoursAlreadyThatDay} are already logged on {date:dd MMM}.");
    }
}
