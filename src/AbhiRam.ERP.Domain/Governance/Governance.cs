using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.HR;

namespace AbhiRam.ERP.Domain.Governance;

public class Shareholder : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(200), Display(Name = "Full name"), ListColumn] public string FullName { get; set; } = "";
    [Lookup(typeof(Employee)), Display(Name = "Linked employee (founders)")] public long? EmployeeId { get; set; }
    [Display(Name = "Director"), ListColumn] public bool IsDirector { get; set; }
    [StringLength(8), Display(Name = "DIN"), ListColumn] public string? Din { get; set; }
    [StringLength(10), Display(Name = "PAN"), Sensitive] public string? Pan { get; set; }
    [Display(Name = "Appointed as director on")] public DateOnly? AppointedOn { get; set; }
    [EmailAddress, StringLength(256)] public string? Email { get; set; }
    public string DisplayName => FullName;
}

public enum ShareEntryType { Allotment = 1, [Display(Name = "Transfer in")] TransferIn = 2, [Display(Name = "Transfer out")] TransferOut = 3, Buyback = 4 }

/// <summary>Append-only share register. Ownership % is always computed from these rows.</summary>
public class ShareholdingEntry : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Shareholder)), Display(Name = "Shareholder"), ListColumn] public long ShareholderId { get; set; }
    [Display(Name = "Date"), ListColumn] public DateOnly EntryDate { get; set; }
    [Display(Name = "Type"), ListColumn] public ShareEntryType EntryType { get; set; }
    [Range(1, long.MaxValue), Display(Name = "Number of shares"), ListColumn] public long Shares { get; set; }
    [StringLength(30), Display(Name = "Share class"), ListColumn] public string ShareClass { get; set; } = "Equity";
    [Display(Name = "Face value per share"), ListColumn] public decimal FaceValue { get; set; }
    [Display(Name = "Price paid per share")] public decimal? PricePerShare { get; set; }
    [Lookup(typeof(Resolution)), Display(Name = "Board resolution")] public long? ResolutionId { get; set; }
    [StringLength(300)] public string? Notes { get; set; }
    public long SignedShares => EntryType is ShareEntryType.TransferOut or ShareEntryType.Buyback ? -Shares : Shares;
    public string DisplayName => $"{EntryType} {Shares:N0}";
}

public enum FounderTxnType
{
    [Display(Name = "Capital contribution")] CapitalContribution = 1, [Display(Name = "Founder loan to company")] LoanIn = 2,
    [Display(Name = "Loan repayment to founder")] LoanRepayment = 3, [Display(Name = "Director remuneration")] Remuneration = 4,
    Dividend = 5, Reimbursement = 6,
}

public class FounderTransaction : CompanyEntity, IPostable, IHasDisplayName
{
    [Lookup(typeof(Shareholder)), Display(Name = "Founder / director"), ListColumn] public long ShareholderId { get; set; }
    [ListColumn] public FounderTxnType Type { get; set; }
    [Display(Name = "Date"), ListColumn] public DateOnly TxnDate { get; set; }
    [Range(0.01, 1_000_000_000), ListColumn] public decimal Amount { get; set; }
    [Required, StringLength(3), ListColumn] public string Currency { get; set; } = Common.Currency.INR;
    [Display(Name = "Exchange rate to base (1 for INR)")] public decimal ExchangeRate { get; set; } = 1m;
    [Lookup(typeof(Banking.BankAccount)), Display(Name = "Bank account")] public long? BankAccountId { get; set; }
    [Lookup(typeof(Resolution)), Display(Name = "Board resolution")] public long? ResolutionId { get; set; }
    [StringLength(300)] public string? Notes { get; set; }
    [ListColumn, WorkflowManaged] public DocStatus Status { get; set; }
    [WorkflowManaged, Display(Name = "Approved by")] public string? ApprovedBy { get; set; }
    [ScaffoldColumn(false)] public long? JournalEntryId { get; set; }
    public bool IsPosted => Status == DocStatus.Posted;
    public string DisplayName => $"{Type} {TxnDate:dd MMM yyyy}";
}

public enum MeetingType { Board = 1, [Display(Name = "Annual general meeting")] Agm = 2, [Display(Name = "Extraordinary general meeting")] Egm = 3, Committee = 4 }

public class BoardMeeting : CompanyEntity, IHasDisplayName
{
    [Display(Name = "Type"), ListColumn] public MeetingType MeetingType { get; set; } = MeetingType.Board;
    [Display(Name = "Meeting date"), ListColumn] public DateOnly MeetingDate { get; set; }
    [StringLength(200), ListColumn] public string? Venue { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Attendees")] public string? Attendees { get; set; }
    [Multiline, StringLength(4000)] public string? Agenda { get; set; }
    [Multiline, StringLength(8000)] public string? Minutes { get; set; }
    [Display(Name = "Minutes signed"), ListColumn] public bool MinutesSigned { get; set; }
    public string DisplayName => $"{MeetingType} meeting {MeetingDate:dd MMM yyyy}";
}

public enum ResolutionStatus { Proposed = 1, Passed = 2, Rejected = 3, Withdrawn = 4 }

public class Resolution : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(BoardMeeting)), Display(Name = "Meeting"), ListColumn] public long? BoardMeetingId { get; set; }
    [Required, StringLength(30), Display(Name = "Resolution no."), ListColumn] public string Number { get; set; } = "";
    [Required, StringLength(300), ListColumn] public string Title { get; set; } = "";
    [Display(Name = "Passed on"), ListColumn] public DateOnly? PassedOn { get; set; }
    [ListColumn] public ResolutionStatus Status { get; set; } = ResolutionStatus.Proposed;
    [Multiline, StringLength(8000)] public string? Text { get; set; }
    public string DisplayName => $"{Number} {Title}";
}
