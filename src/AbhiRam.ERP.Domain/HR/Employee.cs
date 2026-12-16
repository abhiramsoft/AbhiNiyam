using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Organization;

namespace AbhiRam.ERP.Domain.HR;

public enum EmploymentType { Founder = 1, [Display(Name = "Full time")] FullTime = 2, Intern = 3, Contractor = 4, [Display(Name = "Part time")] PartTime = 5 }
public enum EmploymentStatus { Offered = 1, Onboarding = 2, Active = 3, Probation = 4, [Display(Name = "Notice period")] Notice = 5, Exited = 6 }

public class Employee : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(20), Display(Name = "Employee ID"), ListColumn, WorkflowManaged] public string EmployeeCode { get; set; } = "";
    [Required, StringLength(100), Display(Name = "First name"), ListColumn] public string FirstName { get; set; } = "";
    [StringLength(100), Display(Name = "Last name"), ListColumn] public string? LastName { get; set; }
    [EmailAddress, StringLength(256), Display(Name = "Work email"), ListColumn] public string? WorkEmail { get; set; }
    [EmailAddress, StringLength(256), Display(Name = "Personal email")] public string? PersonalEmail { get; set; }
    [Phone, StringLength(20)] public string? Mobile { get; set; }
    [Display(Name = "Date of birth"), Sensitive] public DateOnly? DateOfBirth { get; set; }
    [StringLength(20)] public string? Gender { get; set; }
    [Display(Name = "Employment type"), ListColumn] public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    [Display(Name = "Status"), ListColumn] public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Onboarding;
    [Display(Name = "Joining date"), ListColumn] public DateOnly? JoiningDate { get; set; }
    [Display(Name = "Probation ends")] public DateOnly? ProbationEndDate { get; set; }
    [Display(Name = "Exit date")] public DateOnly? ExitDate { get; set; }
    [Lookup(typeof(Department)), Display(Name = "Department"), ListColumn] public long? DepartmentId { get; set; }
    [Lookup(typeof(Designation)), Display(Name = "Designation"), ListColumn] public long? DesignationId { get; set; }
    [Lookup(typeof(Location)), Display(Name = "Location")] public long? LocationId { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "Reporting manager")] public long? ReportingManagerId { get; set; }
    [Lookup(typeof(CostCenter)), Display(Name = "Cost center")] public long? CostCenterId { get; set; }
    [Multiline, StringLength(500), Display(Name = "Current address"), Sensitive] public string? Address { get; set; }
    [StringLength(100), Display(Name = "Emergency contact name")] public string? EmergencyContactName { get; set; }
    [StringLength(20), Display(Name = "Emergency contact phone")] public string? EmergencyContactPhone { get; set; }
    [StringLength(10), Display(Name = "PAN"), Sensitive] public string? Pan { get; set; }
    [StringLength(4), Display(Name = "Aadhaar (last 4 digits only)"), Sensitive] public string? AadhaarLast4 { get; set; }
    [StringLength(100), Display(Name = "Bank name"), Sensitive] public string? BankName { get; set; }
    [StringLength(30), Display(Name = "Bank account number"), Sensitive] public string? BankAccountNumber { get; set; }
    [StringLength(11), Display(Name = "IFSC"), Sensitive] public string? Ifsc { get; set; }
    [Multiline, StringLength(1000)] public string? Education { get; set; }
    [Multiline, StringLength(1000), Display(Name = "Previous experience")] public string? Experience { get; set; }
    [Multiline, StringLength(1000), Display(Name = "Skills (captured at onboarding)")] public string? Skills { get; set; }
    [Display(Name = "Cost rate per hour (base currency)"), Sensitive] public decimal CostRatePerHour { get; set; }
    [ScaffoldColumn(false)] public string? UserId { get; set; }
    /// <summary>Profile photo in the file store; set only through the photo upload, never the edit form.</summary>
    [ScaffoldColumn(false)] public string? PhotoPath { get; set; }
    [ScaffoldColumn(false)] public string? PhotoContentType { get; set; }
    /// <summary>Bumped on every photo change so browsers fetch the new one.</summary>
    [ScaffoldColumn(false)] public int PhotoVersion { get; set; }

    public string FullName => string.IsNullOrWhiteSpace(LastName) ? FirstName : $"{FirstName} {LastName}";
    public string DisplayName => $"{FullName} ({EmployeeCode})";
    public bool IsCurrent => EmploymentStatus is not (EmploymentStatus.Exited or EmploymentStatus.Offered);
}

public enum InternshipStatus { Offered = 1, Onboarding = 2, Active = 3, Completed = 4, [Display(Name = "Converted to full time")] Converted = 5, Ended = 6 }

public class Internship : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Intern"), ListColumn] public long EmployeeId { get; set; }
    [Display(Name = "Start date"), ListColumn] public DateOnly StartDate { get; set; }
    [Display(Name = "Planned end date"), ListColumn] public DateOnly PlannedEndDate { get; set; }
    [Display(Name = "Actual end date")] public DateOnly? ActualEndDate { get; set; }
    [Display(Name = "Monthly stipend"), ListColumn, Range(0, 10_000_000)] public decimal StipendAmount { get; set; }
    [Required, StringLength(3), Display(Name = "Stipend currency")] public string StipendCurrency { get; set; } = Currency.INR;
    [Lookup(typeof(Employee)), Display(Name = "Mentor"), ListColumn] public long? MentorEmployeeId { get; set; }
    [Lookup(typeof(Projects.Project)), Display(Name = "Allocated project"), ListColumn] public long? AllocatedProjectId { get; set; }
    [ListColumn] public InternshipStatus Status { get; set; } = InternshipStatus.Offered;
    [Multiline, StringLength(2000), Display(Name = "Learning objectives")] public string? LearningObjectives { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Full-time conversion assessment")] public string? ConversionAssessment { get; set; }
    public string DisplayName => $"Internship #{Id}";
}

public class OnboardingItem : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Employee"), ListColumn] public long EmployeeId { get; set; }
    [Display(Name = "Order")] public int SortOrder { get; set; }
    [Required, StringLength(150), ListColumn] public string Title { get; set; } = "";
    [Lookup(typeof(Employee)), Display(Name = "Owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
    [Display(Name = "Due date"), ListColumn] public DateOnly? DueDate { get; set; }
    [Display(Name = "Completed on"), ListColumn] public DateOnly? CompletedOn { get; set; }
    [StringLength(500)] public string? Notes { get; set; }
    public string DisplayName => Title;

    public static readonly string[] StandardChecklist =
    [
        "Welcome and company introduction", "Company policies", "Internship agreement signed", "Document collection",
        "Email and system access", "GitHub access", "Development environment setup", "Product architecture introduction",
        "Coding standards", "Security guidelines", "Mentor assignment", "First task assignment",
    ];
}
