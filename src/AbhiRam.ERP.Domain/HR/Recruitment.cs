using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Organization;

namespace AbhiRam.ERP.Domain.HR;

public enum OpeningStatus { Draft = 1, Open = 2, [Display(Name = "On hold")] OnHold = 3, Filled = 4, Closed = 5 }

public class JobOpening : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(150), ListColumn] public string Title { get; set; } = "";
    [Lookup(typeof(Department)), Display(Name = "Department"), ListColumn] public long? DepartmentId { get; set; }
    [Display(Name = "Employment type"), ListColumn] public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    [ListColumn] public int Positions { get; set; } = 1;
    [ListColumn] public OpeningStatus Status { get; set; } = OpeningStatus.Draft;
    [Display(Name = "Budget per month")] public decimal? BudgetPerMonth { get; set; }
    [Display(Name = "Recruitment cost so far")] public decimal RecruitmentCost { get; set; }
    [Multiline, StringLength(8000), Display(Name = "Job description")] public string? Description { get; set; }
    public string DisplayName => Title;
}

public enum CandidateStage { Applied = 1, Screening = 2, Interview = 3, Selected = 4, Offered = 5, Joined = 6, Rejected = 7, Withdrawn = 8 }

public class Candidate : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(150), Display(Name = "Full name"), ListColumn] public string FullName { get; set; } = "";
    [EmailAddress, StringLength(256), ListColumn] public string? Email { get; set; }
    [Phone, StringLength(20)] public string? Phone { get; set; }
    [Lookup(typeof(JobOpening)), Display(Name = "Job opening"), ListColumn] public long? JobOpeningId { get; set; }
    [StringLength(100), ListColumn] public string? Source { get; set; }
    [ListColumn] public CandidateStage Stage { get; set; } = CandidateStage.Applied;
    [Display(Name = "Total experience (years)")] public decimal? ExperienceYears { get; set; }
    [Multiline, StringLength(1000)] public string? Skills { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Evaluation")] public string? Evaluation { get; set; }
    public string DisplayName => FullName;
}

public class Interview : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Candidate)), Display(Name = "Candidate"), ListColumn] public long CandidateId { get; set; }
    [Display(Name = "Scheduled at (UTC)"), ListColumn] public DateTime ScheduledAtUtc { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "Interviewer"), ListColumn] public long? InterviewerEmployeeId { get; set; }
    [StringLength(50), ListColumn] public string? Round { get; set; }
    [Range(1, 5), ListColumn] public int? Rating { get; set; }
    [Multiline, StringLength(2000)] public string? Feedback { get; set; }
    [ListColumn] public bool? Recommended { get; set; }
    public string DisplayName => $"{Round} {ScheduledAtUtc:dd MMM}";
}

public enum OfferStatus { Draft = 1, [Display(Name = "Pending approval")] PendingApproval = 2, Approved = 3, Sent = 4, Accepted = 5, Declined = 6, Withdrawn = 7 }

public class Offer : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Candidate)), Display(Name = "Candidate"), ListColumn] public long? CandidateId { get; set; }
    [Required, StringLength(150), Display(Name = "Candidate name"), ListColumn] public string CandidateName { get; set; } = "";
    [Lookup(typeof(Designation)), Display(Name = "Designation"), ListColumn] public long? DesignationId { get; set; }
    [Display(Name = "Employment type"), ListColumn] public EmploymentType EmploymentType { get; set; } = EmploymentType.Intern;
    [Display(Name = "Joining date"), ListColumn] public DateOnly JoiningDate { get; set; }
    [Display(Name = "Monthly pay (stipend or gross salary)"), ListColumn] public decimal MonthlyPay { get; set; }
    [Required, StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
    [Display(Name = "Duration in months (interns)")] public int? DurationMonths { get; set; }
    [Lookup(typeof(Projects.Project)), Display(Name = "Initial project")] public long? ProjectId { get; set; }
    [ListColumn, WorkflowManaged] public OfferStatus Status { get; set; } = OfferStatus.Draft;
    [WorkflowManaged, Display(Name = "Approved by")] public string? ApprovedBy { get; set; }
    [Multiline, StringLength(4000), Display(Name = "Additional terms")] public string? Terms { get; set; }
    public string DisplayName => $"Offer to {CandidateName}";
}
