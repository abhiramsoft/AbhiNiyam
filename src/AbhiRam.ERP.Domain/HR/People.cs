using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;

namespace AbhiRam.ERP.Domain.HR;

public enum AttendanceStatus { Present = 1, [Display(Name = "Work from home")] WorkFromHome = 2, [Display(Name = "Half day")] HalfDay = 3, Absent = 4, [Display(Name = "On leave")] OnLeave = 5, Holiday = 6 }

public class AttendanceDay : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Employee"), ListColumn] public long EmployeeId { get; set; }
    [ListColumn] public DateOnly Date { get; set; }
    [Display(Name = "Check-in (UTC)"), ListColumn] public DateTime? CheckInUtc { get; set; }
    [Display(Name = "Check-out (UTC)"), ListColumn] public DateTime? CheckOutUtc { get; set; }
    [ListColumn] public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    [StringLength(300), Display(Name = "Correction reason")] public string? CorrectionReason { get; set; }
    public decimal WorkedHours => CheckInUtc is { } i && CheckOutUtc is { } o && o > i ? Math.Round((decimal)(o - i).TotalHours, 2) : 0m;
    public string DisplayName => $"{Date:dd MMM yyyy}";
}

public class LeaveType : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(50), ListColumn] public string Name { get; set; } = "";
    [Display(Name = "Days per year"), ListColumn, Range(0, 365)] public decimal AnnualDays { get; set; }
    [Display(Name = "Paid"), ListColumn] public bool IsPaid { get; set; } = true;
    [Display(Name = "Applies to interns"), ListColumn] public bool AppliesToInterns { get; set; }
    public string DisplayName => Name;
}

public enum ApprovalStatus { Draft = 0, Submitted = 1, Approved = 2, Rejected = 3, Cancelled = 4 }

public class LeaveRequest : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Employee"), ListColumn, WorkflowManaged] public long EmployeeId { get; set; }
    [Lookup(typeof(LeaveType)), Display(Name = "Leave type"), ListColumn] public long LeaveTypeId { get; set; }
    [Display(Name = "From"), ListColumn] public DateOnly FromDate { get; set; }
    [Display(Name = "To"), ListColumn] public DateOnly ToDate { get; set; }
    [Display(Name = "Half day")] public bool HalfDay { get; set; }
    [Required, StringLength(500)] public string Reason { get; set; } = "";
    [ListColumn, WorkflowManaged] public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    [WorkflowManaged, Display(Name = "Decided by")] public string? DecidedBy { get; set; }
    [StringLength(500), WorkflowManaged, Display(Name = "Decision comment")] public string? DecisionComment { get; set; }
    [ListColumn, Display(Name = "Days")] public decimal Days => HalfDay ? 0.5m : ToDate.DayNumber - FromDate.DayNumber + 1;
    public string DisplayName => $"Leave {FromDate:dd MMM} to {ToDate:dd MMM}";
}

public enum ReviewType { [Display(Name = "Weekly (intern)")] Weekly = 1, Monthly = 2, Quarterly = 3, Annual = 4, [Display(Name = "Probation")] Probation = 5, [Display(Name = "Performance improvement plan")] Pip = 6 }

public class PerformanceReview : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Employee"), ListColumn] public long EmployeeId { get; set; }
    [Display(Name = "Review type"), ListColumn] public ReviewType ReviewType { get; set; } = ReviewType.Monthly;
    [Display(Name = "Period start"), ListColumn] public DateOnly PeriodStart { get; set; }
    [Display(Name = "Period end"), ListColumn] public DateOnly PeriodEnd { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "Reviewer"), ListColumn] public long? ReviewerEmployeeId { get; set; }
    [Range(1, 5), Display(Name = "Rating (1 to 5)"), ListColumn] public int? Rating { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Goals and KPIs")] public string? Goals { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Self assessment")] public string? SelfAssessment { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Manager feedback")] public string? ManagerFeedback { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Code review and QA results")] public string? QualityNotes { get; set; }
    [Multiline, StringLength(1000), Display(Name = "Next steps")] public string? NextSteps { get; set; }
    public string DisplayName => $"{ReviewType} review {PeriodStart:MMM yyyy}";
}

public class TrainingRecord : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Employee"), ListColumn] public long EmployeeId { get; set; }
    [Required, StringLength(150), ListColumn] public string Topic { get; set; } = "";
    [StringLength(100), ListColumn] public string? Provider { get; set; }
    [Display(Name = "Planned date"), ListColumn] public DateOnly? PlannedDate { get; set; }
    [Display(Name = "Completed on"), ListColumn] public DateOnly? CompletedOn { get; set; }
    [StringLength(500)] public string? Outcome { get; set; }
    public string DisplayName => Topic;
}

public enum SeparationType { Resignation = 1, Termination = 2, [Display(Name = "End of internship")] InternshipEnd = 3, Retirement = 4 }

public class Separation : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Employee"), ListColumn] public long EmployeeId { get; set; }
    [ListColumn] public SeparationType Type { get; set; }
    [Display(Name = "Notice date"), ListColumn] public DateOnly NoticeDate { get; set; }
    [Display(Name = "Last working day"), ListColumn] public DateOnly LastWorkingDay { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Exit interview notes")] public string? ExitInterview { get; set; }
    [Display(Name = "Full and final amount")] public decimal? FullAndFinalAmount { get; set; }
    [Display(Name = "Settlement paid on"), ListColumn] public DateOnly? SettlementPaidOn { get; set; }
    [Display(Name = "Experience certificate issued"), ListColumn] public bool ExperienceCertificateIssued { get; set; }
    public string DisplayName => $"{Type} {LastWorkingDay:dd MMM yyyy}";
}
