using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;

namespace AbhiRam.ERP.Domain.Marketing
{
    public enum CampaignChannel { LinkedIn = 1, Email = 2, Website = 3, [Display(Name = "Social media")] Social = 4, Event = 5, Referral = 6, Other = 7 }
    public enum CampaignStatus { Planned = 1, Running = 2, Completed = 3, Cancelled = 4 }

    public class Campaign : CompanyEntity, IHasDisplayName
    {
        [Required, StringLength(150), ListColumn] public string Name { get; set; } = "";
        [ListColumn] public CampaignChannel Channel { get; set; }
        [Lookup(typeof(Product)), Display(Name = "Product"), ListColumn] public long? ProductId { get; set; }
        [Display(Name = "Start"), ListColumn] public DateOnly? StartDate { get; set; }
        [Display(Name = "End"), ListColumn] public DateOnly? EndDate { get; set; }
        [Display(Name = "Budget (base currency)")] public decimal? Budget { get; set; }
        [Display(Name = "Actual spend (base currency)"), ListColumn] public decimal ActualSpend { get; set; }
        [ListColumn] public CampaignStatus Status { get; set; } = CampaignStatus.Planned;
        [Multiline, StringLength(2000)] public string? Goal { get; set; }
        public string DisplayName => Name;
    }

    public enum ContentStatus { Idea = 1, Drafting = 2, Review = 3, Scheduled = 4, Published = 5 }

    public class ContentItem : CompanyEntity, IHasDisplayName
    {
        [Required, StringLength(200), ListColumn] public string Title { get; set; } = "";
        [StringLength(50), Display(Name = "Type (post, brochure, case study...)"), ListColumn] public string? ContentType { get; set; }
        [Lookup(typeof(Campaign)), Display(Name = "Campaign"), ListColumn] public long? CampaignId { get; set; }
        [Display(Name = "Publish date"), ListColumn] public DateOnly? PublishDate { get; set; }
        [Lookup(typeof(Employee)), Display(Name = "Owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
        [ListColumn] public ContentStatus Status { get; set; } = ContentStatus.Idea;
        [StringLength(300)] public string? Url { get; set; }
        public string DisplayName => Title;
    }
}

namespace AbhiRam.ERP.Domain.Procurement
{
    using AbhiRam.ERP.Domain.Finance;

    public class Vendor : CompanyEntity, IHasDisplayName
    {
        [Required, StringLength(200), ListColumn] public string Name { get; set; } = "";
        [StringLength(100), ListColumn] public string? Category { get; set; }
        [StringLength(150), Display(Name = "Contact person")] public string? ContactName { get; set; }
        [EmailAddress, StringLength(256), ListColumn] public string? Email { get; set; }
        [Phone, StringLength(20)] public string? Phone { get; set; }
        [StringLength(15), Display(Name = "GSTIN")] public string? Gstin { get; set; }
        [StringLength(10), Display(Name = "PAN")] public string? Pan { get; set; }
        [StringLength(2), Display(Name = "Country"), ListColumn] public string CountryCode { get; set; } = "IN";
        [Range(1, 5), Display(Name = "Performance rating"), ListColumn] public int? Rating { get; set; }
        public string DisplayName => Name;
    }

    public class PurchaseOrder : CompanyEntity, IHasDisplayName
    {
        [ListColumn, WorkflowManaged, Display(Name = "PO number")] public string Number { get; set; } = "";
        [Lookup(typeof(Vendor)), Display(Name = "Vendor"), ListColumn] public long VendorId { get; set; }
        [Required, StringLength(500), ListColumn] public string Description { get; set; } = "";
        [Lookup(typeof(Project)), Display(Name = "Project")] public long? ProjectId { get; set; }
        [Display(Name = "Order date"), ListColumn] public DateOnly OrderDate { get; set; }
        [Range(0.01, 1_000_000_000), ListColumn] public decimal Amount { get; set; }
        [Required, StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
        [ListColumn, WorkflowManaged] public DocStatus Status { get; set; }
        [WorkflowManaged, Display(Name = "Approved by")] public string? ApprovedBy { get; set; }
        public string DisplayName => string.IsNullOrEmpty(Number) ? $"Draft PO #{Id}" : Number;
    }

    public class VendorBill : CompanyEntity, IPostable, IHasDisplayName
    {
        [Lookup(typeof(Vendor)), Display(Name = "Vendor"), ListColumn] public long VendorId { get; set; }
        [Lookup(typeof(PurchaseOrder)), Display(Name = "Purchase order")] public long? PurchaseOrderId { get; set; }
        [Required, StringLength(50), Display(Name = "Vendor invoice no."), ListColumn] public string BillNumber { get; set; } = "";
        [Display(Name = "Bill date"), ListColumn] public DateOnly BillDate { get; set; }
        [Display(Name = "Due date"), ListColumn] public DateOnly DueDate { get; set; }
        [Lookup(typeof(LedgerAccount)), Display(Name = "Expense or asset account")] public long ExpenseAccountId { get; set; }
        [Lookup(typeof(Project)), Display(Name = "Project")] public long? ProjectId { get; set; }
        [Range(0.01, 1_000_000_000), ListColumn] public decimal Amount { get; set; }
        [Required, StringLength(3), ListColumn] public string Currency { get; set; } = Common.Currency.INR;
        [Display(Name = "Exchange rate to base (1 for INR)")] public decimal ExchangeRate { get; set; } = 1m;
        [ListColumn, WorkflowManaged] public DocStatus Status { get; set; }
        [WorkflowManaged, Display(Name = "Amount paid")] public decimal AmountPaid { get; set; }
        [WorkflowManaged, Display(Name = "Approved by")] public string? ApprovedBy { get; set; }
        [ScaffoldColumn(false)] public long? JournalEntryId { get; set; }
        public bool IsPosted => Status == DocStatus.Posted;
        public string DisplayName => BillNumber;
    }

    public class Subscription : CompanyEntity, IHasDisplayName
    {
        [Required, StringLength(150), ListColumn] public string Name { get; set; } = "";
        [Lookup(typeof(Vendor)), Display(Name = "Vendor"), ListColumn] public long? VendorId { get; set; }
        [StringLength(50), Display(Name = "Billing cycle"), ListColumn] public string? BillingCycle { get; set; } = "Monthly";
        [Display(Name = "Cost per cycle"), ListColumn] public decimal Cost { get; set; }
        [Required, StringLength(3), ListColumn] public string Currency { get; set; } = Common.Currency.INR;
        [Display(Name = "Next renewal"), ListColumn] public DateOnly? RenewalDate { get; set; }
        [Lookup(typeof(Employee)), Display(Name = "Owner")] public long? OwnerEmployeeId { get; set; }
        [ListColumn] public bool IsActive { get; set; } = true;
        public string DisplayName => Name;
    }
}

namespace AbhiRam.ERP.Domain.Compliance
{
    public enum ComplianceCategory { MCA = 1, ROC = 2, GST = 3, [Display(Name = "Income tax / TDS")] IncomeTax = 4, [Display(Name = "Professional tax")] ProfessionalTax = 5, Payroll = 6, Contracts = 7, [Display(Name = "Intellectual property")] IP = 8, [Display(Name = "Data protection")] DataProtection = 9, Security = 10, Other = 11 }
    public enum ComplianceStatus { [Display(Name = "Not started")] NotStarted = 1, [Display(Name = "In progress")] InProgress = 2, [Display(Name = "Filed / done")] Done = 3, [Display(Name = "Not applicable")] NotApplicable = 4 }
    public enum Recurrence { None = 0, Monthly = 1, Quarterly = 2, Yearly = 3 }

    public class ComplianceItem : CompanyEntity, IHasDisplayName
    {
        [Required, StringLength(200), ListColumn] public string Title { get; set; } = "";
        [ListColumn] public ComplianceCategory Category { get; set; }
        [Display(Name = "Due date"), ListColumn] public DateOnly DueDate { get; set; }
        [Display(Name = "Repeats")] public Recurrence Recurrence { get; set; }
        [Lookup(typeof(Employee)), Display(Name = "Owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
        [Display(Name = "Remind days before"), Range(0, 365)] public int ReminderDays { get; set; } = 7;
        [ListColumn] public ComplianceStatus Status { get; set; } = ComplianceStatus.NotStarted;
        [Display(Name = "Completed on"), ListColumn] public DateOnly? CompletedOn { get; set; }
        [Display(Name = "Applicability confirmed by a founder or advisor")] public bool ApplicabilityConfirmed { get; set; }
        [Multiline, StringLength(2000)] public string? Notes { get; set; }
        public string DisplayName => Title;
    }
}

namespace AbhiRam.ERP.Domain.Documents
{
    public enum DocumentCategory
    {
        [Display(Name = "Employee documents")] Employee = 1, [Display(Name = "Internship agreements")] Internship = 2, [Display(Name = "Company registration")] Registration = 3,
        Financial = 4, [Display(Name = "Customer agreements")] CustomerAgreement = 5, NDA = 6, [Display(Name = "Product documentation")] Product = 7,
        Technical = 8, Project = 9, Compliance = 10, [Display(Name = "Board records")] Board = 11, Policy = 12, Other = 13,
    }

    public class Document : CompanyEntity, IHasDisplayName
    {
        [Required, StringLength(200), ListColumn] public string Title { get; set; } = "";
        [ListColumn] public DocumentCategory Category { get; set; }
        [ListColumn] public int Version { get; set; } = 1;
        [ScaffoldColumn(false)] public long? PreviousVersionId { get; set; }
        [ScaffoldColumn(false)] public string StoragePath { get; set; } = "";
        [ScaffoldColumn(false)] public string FileName { get; set; } = "";
        [ScaffoldColumn(false)] public string ContentType { get; set; } = "";
        [ScaffoldColumn(false)] public long SizeBytes { get; set; }
        [ScaffoldColumn(false)] public string Sha256 { get; set; } = "";
        [Display(Name = "Expires on"), ListColumn] public DateOnly? ExpiresOn { get; set; }
        [Display(Name = "Confidential (HR, finance, board)"), ListColumn] public bool IsConfidential { get; set; }
        [StringLength(50), Display(Name = "Linked record type")] public string? EntityType { get; set; }
        [Display(Name = "Linked record id")] public long? EntityId { get; set; }
        [StringLength(500)] public string? Notes { get; set; }
        public string DisplayName => $"{Title} v{Version}";
    }
}

namespace AbhiRam.ERP.Domain.Support
{
    public enum TicketStatus { Open = 1, [Display(Name = "In progress")] InProgress = 2, [Display(Name = "Waiting on customer")] WaitingCustomer = 3, Resolved = 4, Closed = 5, Escalated = 6 }

    public class Ticket : CompanyEntity, IHasDisplayName
    {
        [ListColumn, WorkflowManaged, Display(Name = "Ticket no.")] public string Number { get; set; } = "";
        [Required, StringLength(200), ListColumn] public string Subject { get; set; } = "";
        [Lookup(typeof(Crm.Customer)), Display(Name = "Customer"), ListColumn] public long? CustomerId { get; set; }
        [Lookup(typeof(Product)), Display(Name = "Product"), ListColumn] public long? ProductId { get; set; }
        [StringLength(50), ListColumn] public string? Category { get; set; }
        [ListColumn] public Priority Priority { get; set; } = Priority.Medium;
        [Lookup(typeof(Employee)), Display(Name = "Assigned engineer"), ListColumn] public long? AssigneeEmployeeId { get; set; }
        [ListColumn] public TicketStatus Status { get; set; } = TicketStatus.Open;
        [Display(Name = "Response due (UTC)")] public DateTime? ResponseDueUtc { get; set; }
        [Display(Name = "Resolution due (UTC)"), ListColumn] public DateTime? ResolutionDueUtc { get; set; }
        [Display(Name = "First response at (UTC)")] public DateTime? FirstResponseUtc { get; set; }
        [Display(Name = "Resolved at (UTC)")] public DateTime? ResolvedAtUtc { get; set; }
        [Multiline, StringLength(8000)] public string? Description { get; set; }
        [Multiline, StringLength(4000), Display(Name = "Root cause")] public string? RootCause { get; set; }
        [Range(1, 5), Display(Name = "Customer satisfaction")] public int? Satisfaction { get; set; }
        public string DisplayName => $"{Number} {Subject}";
    }

    public class KnowledgeArticle : CompanyEntity, IHasDisplayName
    {
        [Required, StringLength(200), ListColumn] public string Title { get; set; } = "";
        [Lookup(typeof(Product)), Display(Name = "Product"), ListColumn] public long? ProductId { get; set; }
        [StringLength(100), ListColumn] public string? Tags { get; set; }
        [Display(Name = "Published"), ListColumn] public bool IsPublished { get; set; }
        [Multiline, StringLength(16000)] public string? Body { get; set; }
        public string DisplayName => Title;
    }
}
