using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;

namespace AbhiRam.ERP.Domain.HR;

public enum OfferLetterStatus { Draft = 0, Final = 1, Sent = 2, Accepted = 3, Declined = 4 }
public enum PayLineKind { Earning = 1, Deduction = 2, [Display(Name = "Employer contribution")] EmployerContribution = 3 }

/// <summary>An editable offer or internship letter with its pay breakdown. The body is a template with {{placeholders}}.</summary>
public class OfferLetter : CompanyEntity, IHasDisplayName
{
    public string Number { get; set; } = "";
    public long? OfferId { get; set; }
    public long? EmployeeId { get; set; }
    [Required, StringLength(150), Display(Name = "Candidate name")] public string CandidateName { get; set; } = "";
    [StringLength(500), Display(Name = "Candidate address")] public string? CandidateAddress { get; set; }
    [EmailAddress, StringLength(256), Display(Name = "Candidate email")] public string? CandidateEmail { get; set; }
    [Required, StringLength(100)] public string Designation { get; set; } = "";
    [Display(Name = "Employment type")] public EmploymentType EmploymentType { get; set; } = EmploymentType.Intern;
    [Display(Name = "Letter date")] public DateOnly LetterDate { get; set; }
    [Display(Name = "Joining date")] public DateOnly JoiningDate { get; set; }
    [Display(Name = "Duration in months (interns)")] public int? DurationMonths { get; set; }
    [Display(Name = "Probation in months")] public int? ProbationMonths { get; set; }
    [StringLength(100), Display(Name = "Work location")] public string? WorkLocation { get; set; }
    [StringLength(100), Display(Name = "Reporting to")] public string? ReportingTo { get; set; }
    [StringLength(100), Display(Name = "Initial project")] public string? InitialProject { get; set; }
    [Required, StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
    [Required, StringLength(16000), Display(Name = "Letter body")] public string Body { get; set; } = "";
    [StringLength(100), Display(Name = "Signatory name")] public string? SignatoryName { get; set; }
    [StringLength(100), Display(Name = "Signatory title")] public string? SignatoryTitle { get; set; }
    public OfferLetterStatus Status { get; set; }
    public List<OfferLetterLine> Lines { get; set; } = [];

    public decimal MonthlyEarnings => Lines.Where(l => l.Kind == PayLineKind.Earning).Sum(l => l.MonthlyAmount);
    public decimal MonthlyDeductions => Lines.Where(l => l.Kind == PayLineKind.Deduction).Sum(l => l.MonthlyAmount);
    public decimal MonthlyEmployerContributions => Lines.Where(l => l.Kind == PayLineKind.EmployerContribution).Sum(l => l.MonthlyAmount);
    public decimal NetMonthly => MonthlyEarnings - MonthlyDeductions;
    /// <summary>Cost to company per year: earnings plus employer contributions, times 12.</summary>
    public decimal AnnualCtc => (MonthlyEarnings + MonthlyEmployerContributions) * 12;
    public string DisplayName => $"{Number} {CandidateName}";

    public const string InternTemplate =
"""
Dear {{CandidateName}},

We are pleased to offer you an internship with {{CompanyName}} as {{Designation}}, starting on {{JoiningDate}} for a period of {{DurationMonths}} months.

You will initially work on {{InitialProject}} and report to {{ReportingTo}}. Your place of work will be {{WorkLocation}}.

You will receive a monthly stipend as set out in the pay summary below, paid by bank transfer after the end of each month and pro-rated for any part month. Your net monthly amount is {{NetMonthly}}.

During the internship you will follow the company's policies on attendance, confidentiality, information security and intellectual property. All work you produce during the internship belongs to the company.

At the end of the internship you will receive an internship completion certificate. Depending on your performance, the company may assess you for a full-time role.

Please sign and return a copy of this letter to confirm your acceptance.
""";

    public const string EmployeeTemplate =
"""
Dear {{CandidateName}},

We are pleased to offer you the position of {{Designation}} with {{CompanyName}}, with effect from {{JoiningDate}}.

You will report to {{ReportingTo}} and will be based at {{WorkLocation}}. You will be on probation for {{ProbationMonths}} months from your joining date.

Your compensation is set out in the salary summary below. Your annual cost to company is {{AnnualCtc}} and your estimated net monthly pay is {{NetMonthly}}. Deductions are made as required by law and may change with the applicable rules.

This offer is subject to verification of your documents and references, and to your signing the company's confidentiality and intellectual property agreement.

Please sign and return a copy of this letter to confirm your acceptance.
""";

    public static readonly (PayLineKind Kind, string Name)[] InternComponents = [(PayLineKind.Earning, "Stipend")];
    public static readonly (PayLineKind Kind, string Name)[] EmployeeComponents =
    [
        (PayLineKind.Earning, "Basic salary"), (PayLineKind.Earning, "House rent allowance"), (PayLineKind.Earning, "Special allowance"),
        (PayLineKind.Deduction, "Employee provident fund"), (PayLineKind.Deduction, "Professional tax"), (PayLineKind.Deduction, "Income tax (TDS)"),
        (PayLineKind.EmployerContribution, "Employer provident fund"),
    ];
}

public class OfferLetterLine : Entity
{
    public long OfferLetterId { get; set; }
    public PayLineKind Kind { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    public decimal MonthlyAmount { get; set; }
    public int SortOrder { get; set; }
}
