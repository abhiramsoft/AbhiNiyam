using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;

namespace AbhiRam.ERP.Domain.Crm;

public enum Region { India = 1, USA = 2, Other = 3 }

public class Customer : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(200), Display(Name = "Company name"), ListColumn] public string Name { get; set; } = "";
    [StringLength(100), ListColumn] public string? Industry { get; set; }
    [ListColumn] public Region Region { get; set; } = Region.India;
    [StringLength(100), ListColumn] public string? City { get; set; }
    [StringLength(15), Display(Name = "GSTIN")] public string? Gstin { get; set; }
    [Display(Name = "Is a paying customer (not just a prospect)"), ListColumn] public bool IsCustomer { get; set; }
    [StringLength(3), Display(Name = "Billing currency")] public string BillingCurrency { get; set; } = Currency.INR;
    [Lookup(typeof(Employee)), Display(Name = "Account owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
    [Range(1, 5), Display(Name = "Satisfaction (1 to 5)")] public int? Satisfaction { get; set; }
    [Multiline, StringLength(1000)] public string? Address { get; set; }
    public string DisplayName => Name;
}

public class Contact : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Customer)), Display(Name = "Company"), ListColumn] public long? CustomerId { get; set; }
    [Required, StringLength(150), Display(Name = "Full name"), ListColumn] public string FullName { get; set; } = "";
    [StringLength(100), ListColumn] public string? Title { get; set; }
    [EmailAddress, StringLength(256), ListColumn] public string? Email { get; set; }
    [Phone, StringLength(20), ListColumn] public string? Phone { get; set; }
    [StringLength(200), Display(Name = "LinkedIn")] public string? LinkedIn { get; set; }
    public string DisplayName => FullName;
}

public enum LeadStatus
{
    [Display(Name = "New lead")] New = 1, Contacted = 2, Qualified = 3, [Display(Name = "Meeting scheduled")] Meeting = 4,
    [Display(Name = "Requirement gathering")] Requirements = 5, [Display(Name = "Proposal submitted")] Proposal = 6, Negotiation = 7, Won = 8, Lost = 9,
}

public class Lead : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(200), Display(Name = "Company"), ListColumn] public string CompanyName { get; set; } = "";
    [StringLength(150), Display(Name = "Contact person"), ListColumn] public string? ContactName { get; set; }
    [EmailAddress, StringLength(256)] public string? Email { get; set; }
    [Phone, StringLength(20)] public string? Phone { get; set; }
    [StringLength(100), ListColumn] public string? Industry { get; set; }
    [ListColumn] public Region Region { get; set; } = Region.India;
    [Lookup(typeof(Marketing.Campaign)), Display(Name = "Source campaign")] public long? CampaignId { get; set; }
    [StringLength(100), Display(Name = "Lead source"), ListColumn] public string? Source { get; set; }
    [Lookup(typeof(Product)), Display(Name = "Interested product")] public long? ProductId { get; set; }
    [Display(Name = "Estimated value"), ListColumn] public decimal? EstimatedValue { get; set; }
    [StringLength(3), Display(Name = "Value currency")] public string ValueCurrency { get; set; } = Currency.INR;
    [Lookup(typeof(Employee)), Display(Name = "Owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
    [Display(Name = "Next follow-up"), ListColumn] public DateOnly? FollowUpDate { get; set; }
    [ListColumn] public LeadStatus Status { get; set; } = LeadStatus.New;
    [Multiline, StringLength(4000), Display(Name = "Business requirements")] public string? Requirements { get; set; }
    [StringLength(300), Display(Name = "Lost reason")] public string? LostReason { get; set; }
    [ScaffoldColumn(false)] public long? ConvertedCustomerId { get; set; }
    public string DisplayName => CompanyName;
}

public class Opportunity : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(200), ListColumn] public string Name { get; set; } = "";
    [Lookup(typeof(Customer)), Display(Name = "Customer or prospect"), ListColumn] public long CustomerId { get; set; }
    [Lookup(typeof(Lead)), Display(Name = "From lead")] public long? LeadId { get; set; }
    [Lookup(typeof(Product)), Display(Name = "Product (blank = services)"), ListColumn] public long? ProductId { get; set; }
    [ListColumn] public LeadStatus Stage { get; set; } = LeadStatus.Qualified;
    [Display(Name = "Value"), ListColumn] public decimal Value { get; set; }
    [StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
    [Range(0, 100), Display(Name = "Probability %"), ListColumn] public int Probability { get; set; } = 20;
    [Display(Name = "Expected close"), ListColumn] public DateOnly? ExpectedClose { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "Owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
    [Multiline, StringLength(2000)] public string? Notes { get; set; }
    public string DisplayName => Name;
}

public enum ActivityType { Call = 1, Email = 2, Meeting = 3, Demo = 4, Note = 5, Task = 6 }

public class Activity : CompanyEntity, IHasDisplayName
{
    [ListColumn] public ActivityType Type { get; set; } = ActivityType.Call;
    [Required, StringLength(200), ListColumn] public string Subject { get; set; } = "";
    [Lookup(typeof(Lead)), Display(Name = "Lead"), ListColumn] public long? LeadId { get; set; }
    [Lookup(typeof(Customer)), Display(Name = "Customer"), ListColumn] public long? CustomerId { get; set; }
    [Display(Name = "When (UTC)"), ListColumn] public DateTime OccurredAtUtc { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "By"), ListColumn] public long? EmployeeId { get; set; }
    [Display(Name = "Follow-up date"), ListColumn] public DateOnly? FollowUpDate { get; set; }
    [Multiline, StringLength(4000)] public string? Notes { get; set; }
    public string DisplayName => Subject;
}

public enum ProposalStatus { Draft = 1, Sent = 2, Accepted = 3, Rejected = 4, Expired = 5 }

public class Proposal : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(30), Display(Name = "Proposal / quote no."), ListColumn] public string Number { get; set; } = "";
    [Lookup(typeof(Opportunity)), Display(Name = "Opportunity"), ListColumn] public long? OpportunityId { get; set; }
    [Lookup(typeof(Customer)), Display(Name = "Customer"), ListColumn] public long CustomerId { get; set; }
    [Display(Name = "Issued on"), ListColumn] public DateOnly IssuedOn { get; set; }
    [Display(Name = "Valid until"), ListColumn] public DateOnly? ValidUntil { get; set; }
    [ListColumn] public decimal Amount { get; set; }
    [StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
    [ListColumn] public ProposalStatus Status { get; set; } = ProposalStatus.Draft;
    [Multiline, StringLength(8000), Display(Name = "Scope and terms")] public string? Scope { get; set; }
    public string DisplayName => Number;
}

public enum ContractStatus { Draft = 1, Active = 2, Expired = 3, Terminated = 4, Renewed = 5 }

public class Contract : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(200), ListColumn] public string Title { get; set; } = "";
    [Lookup(typeof(Customer)), Display(Name = "Customer"), ListColumn] public long? CustomerId { get; set; }
    [Lookup(typeof(Procurement.Vendor)), Display(Name = "Vendor")] public long? VendorId { get; set; }
    [StringLength(50), Display(Name = "Type (MSA, SOW, NDA...)"), ListColumn] public string? ContractType { get; set; }
    [Display(Name = "Start date"), ListColumn] public DateOnly? StartDate { get; set; }
    [Display(Name = "End date"), ListColumn] public DateOnly? EndDate { get; set; }
    [Display(Name = "Renewal reminder (days before end)")] public int RenewalNoticeDays { get; set; } = 30;
    [Display(Name = "Value")] public decimal? Value { get; set; }
    [StringLength(3)] public string? Currency { get; set; }
    [ListColumn] public ContractStatus Status { get; set; } = ContractStatus.Draft;
    public string DisplayName => Title;
}
