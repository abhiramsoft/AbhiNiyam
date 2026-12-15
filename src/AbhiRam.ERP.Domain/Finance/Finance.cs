using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;

namespace AbhiRam.ERP.Domain.Finance;

public enum AccountType { Asset = 1, Liability = 2, Equity = 3, Revenue = 4, Expense = 5 }

public class LedgerAccount : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(20), ListColumn] public string Code { get; set; } = "";
    [Required, StringLength(150), ListColumn] public string Name { get; set; } = "";
    [ListColumn] public AccountType Type { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Parent account")] public long? ParentId { get; set; }
    [Display(Name = "Bank or cash account"), ListColumn] public bool IsBankOrCash { get; set; }
    [StringLength(300)] public string? Description { get; set; }
    public string DisplayName => $"{Code} {Name}";
    /// <summary>Assets and expenses grow with debits; the rest grow with credits.</summary>
    public bool IsDebitNature => Type is AccountType.Asset or AccountType.Expense;
}

public class ExchangeRate : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(3), Display(Name = "From currency"), ListColumn] public string FromCurrency { get; set; } = Currency.USD;
    [Required, StringLength(3), Display(Name = "To currency"), ListColumn] public string ToCurrency { get; set; } = Currency.INR;
    [Display(Name = "Rate date"), ListColumn] public DateOnly RateDate { get; set; }
    [Range(0.00000001, 1_000_000), ListColumn] public decimal Rate { get; set; }
    [Required, StringLength(100), ListColumn] public string Source { get; set; } = "";
    public string DisplayName => $"{FromCurrency}/{ToCurrency} {RateDate:dd MMM yyyy}";
}

public class AccountingPeriodLock : CompanyEntity, IHasDisplayName
{
    [Display(Name = "Books locked up to and including"), ListColumn] public DateOnly LockedThrough { get; set; }
    [StringLength(300), ListColumn] public string? Reason { get; set; }
    public string DisplayName => $"Locked through {LockedThrough:dd MMM yyyy}";
}

public enum JournalStatus { Draft = 0, Posted = 1 }
public enum JournalSource { Manual = 0, Payroll = 1, Invoice = 2, Receipt = 3, Expense = 4, Bank = 5, VendorBill = 6, Capital = 7, Reversal = 8, Opening = 9 }

public class JournalEntry : CompanyEntity, IPostable
{
    public string Number { get; set; } = "";
    public DateOnly EntryDate { get; set; }
    [Required, StringLength(300)] public string Narration { get; set; } = "";
    public JournalStatus Status { get; set; }
    public JournalSource Source { get; set; }
    public long? SourceId { get; set; }
    public long? ReversalOfId { get; set; }
    public long? ReversedById { get; set; }
    public string? PostedBy { get; set; }
    public DateTime? PostedAtUtc { get; set; }
    public List<JournalLine> Lines { get; set; } = [];
    public bool IsPosted => Status == JournalStatus.Posted;

    public void EnsureBalanced()
    {
        if (Lines.Count < 2) throw new BusinessRuleException("A journal entry needs at least two lines.");
        if (Lines.Any(l => l.BaseDebit < 0 || l.BaseCredit < 0 || (l.BaseDebit > 0 && l.BaseCredit > 0) || (l.BaseDebit == 0 && l.BaseCredit == 0)))
            throw new BusinessRuleException("Each line must have either a debit or a credit, not both and not zero.");
        var dr = Lines.Sum(l => l.BaseDebit);
        var cr = Lines.Sum(l => l.BaseCredit);
        if (dr != cr) throw new BusinessRuleException($"Debits ({dr:N2}) and credits ({cr:N2}) must be equal.");
    }
}

public class JournalLine : Entity
{
    public long JournalEntryId { get; set; }
    public long LedgerAccountId { get; set; }
    public LedgerAccount? LedgerAccount { get; set; }
    [StringLength(3)] public string Currency { get; set; } = Common.Currency.INR;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public decimal ExchangeRate { get; set; } = 1m;
    public DateOnly? ExchangeRateDate { get; set; }
    public decimal BaseDebit { get; set; }
    public decimal BaseCredit { get; set; }
    public long? ProjectId { get; set; }
    public long? CostCenterId { get; set; }
    [StringLength(300)] public string? Memo { get; set; }
}

/// <summary>Which ledger accounts the automatic postings use. Configured once by Finance.</summary>
public class PostingSettings : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(LedgerAccount)), Display(Name = "Accounts receivable")] public long? ReceivableAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Service and product revenue")] public long? RevenueAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Output GST payable")] public long? TaxPayableAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Accounts payable (vendors)")] public long? PayableAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Employee reimbursements payable")] public long? EmployeePayableAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Salaries and stipends expense")] public long? PayrollExpenseAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Statutory deductions payable")] public long? DeductionsPayableAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Exchange gain or loss")] public long? FxGainLossAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Share capital")] public long? ShareCapitalAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Founder loans payable")] public long? FounderLoanAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Director remuneration expense")] public long? DirectorRemunerationAccountId { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Dividends (retained earnings)")] public long? DividendAccountId { get; set; }
    public string DisplayName => "Posting accounts";
}

public enum DocStatus { Draft = 0, [Display(Name = "Pending approval")] Submitted = 1, Approved = 2, Posted = 3, Rejected = 4, Cancelled = 5 }

public class Invoice : CompanyEntity, IPostable, IHasDisplayName
{
    [ListColumn, WorkflowManaged, Display(Name = "Invoice no.")] public string Number { get; set; } = "";
    [Lookup(typeof(Crm.Customer)), Display(Name = "Customer"), ListColumn] public long CustomerId { get; set; }
    [Lookup(typeof(Project)), Display(Name = "Project")] public long? ProjectId { get; set; }
    [Lookup(typeof(Milestone)), Display(Name = "Milestone")] public long? MilestoneId { get; set; }
    [Display(Name = "Invoice date"), ListColumn] public DateOnly InvoiceDate { get; set; }
    [Display(Name = "Due date"), ListColumn] public DateOnly DueDate { get; set; }
    [Required, StringLength(3), ListColumn] public string Currency { get; set; } = Common.Currency.INR;
    [Display(Name = "Amount before tax"), Range(0.01, 1_000_000_000), ListColumn] public decimal Amount { get; set; }
    [Display(Name = "Tax amount")] public decimal TaxAmount { get; set; }
    [Display(Name = "Exchange rate to base (1 for INR)")] public decimal ExchangeRate { get; set; } = 1m;
    [Required, Multiline, StringLength(2000)] public string Description { get; set; } = "";
    [Display(Name = "Recurring monthly")] public bool IsRecurring { get; set; }
    [ListColumn, WorkflowManaged] public DocStatus Status { get; set; }
    [WorkflowManaged, Display(Name = "Amount received")] public decimal AmountReceived { get; set; }
    [ScaffoldColumn(false)] public long? JournalEntryId { get; set; }
    public decimal Total => Amount + TaxAmount;
    public decimal Outstanding => Total - AmountReceived;
    public bool IsPosted => Status == DocStatus.Posted;
    public string DisplayName => string.IsNullOrEmpty(Number) ? $"Draft invoice #{Id}" : Number;
}

public enum NoteKind { [Display(Name = "Credit note")] Credit = 1, [Display(Name = "Debit note")] Debit = 2 }

public class Receipt : CompanyEntity, IPostable, IHasDisplayName
{
    [Lookup(typeof(Invoice)), Display(Name = "Invoice"), ListColumn] public long InvoiceId { get; set; }
    [Lookup(typeof(Banking.BankAccount)), Display(Name = "Received into"), ListColumn] public long BankAccountId { get; set; }
    [Display(Name = "Received on"), ListColumn] public DateOnly ReceivedOn { get; set; }
    [Display(Name = "Amount (invoice currency)"), Range(0.01, 1_000_000_000), ListColumn] public decimal Amount { get; set; }
    [Display(Name = "Exchange rate on receipt date (1 for INR)")] public decimal ExchangeRate { get; set; } = 1m;
    [StringLength(100), Display(Name = "Bank reference"), ListColumn] public string? Reference { get; set; }
    [ListColumn, WorkflowManaged] public DocStatus Status { get; set; }
    [ScaffoldColumn(false)] public long? JournalEntryId { get; set; }
    public bool IsPosted => Status == DocStatus.Posted;
    public string DisplayName => $"Receipt {ReceivedOn:dd MMM yyyy}";
}

public class ExpenseCategory : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [Lookup(typeof(LedgerAccount)), Display(Name = "Expense account"), ListColumn] public long? LedgerAccountId { get; set; }
    public string DisplayName => Name;
}

public class ExpenseClaim : CompanyEntity, IPostable, IHasDisplayName
{
    [Lookup(typeof(Employee)), Display(Name = "Claimant"), ListColumn, WorkflowManaged] public long EmployeeId { get; set; }
    [Lookup(typeof(ExpenseCategory)), Display(Name = "Category"), ListColumn] public long ExpenseCategoryId { get; set; }
    [Lookup(typeof(Project)), Display(Name = "Project")] public long? ProjectId { get; set; }
    [Display(Name = "Expense date"), ListColumn] public DateOnly ExpenseDate { get; set; }
    [Required, StringLength(3), ListColumn] public string Currency { get; set; } = Common.Currency.INR;
    [Range(0.01, 100_000_000), ListColumn] public decimal Amount { get; set; }
    [Display(Name = "Exchange rate to base (1 for INR)")] public decimal ExchangeRate { get; set; } = 1m;
    [Required, StringLength(500)] public string Description { get; set; } = "";
    [Display(Name = "Founder reimbursement")] public bool IsFounderReimbursement { get; set; }
    [ListColumn, WorkflowManaged] public DocStatus Status { get; set; }
    [WorkflowManaged, Display(Name = "Approved by")] public string? ApprovedBy { get; set; }
    [WorkflowManaged, Display(Name = "Reimbursed on")] public DateOnly? ReimbursedOn { get; set; }
    [ScaffoldColumn(false)] public long? JournalEntryId { get; set; }
    public bool IsPosted => Status == DocStatus.Posted;
    public string DisplayName => $"{Description} ({Amount:N2} {Currency})";
}

public class Budget : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [Display(Name = "Financial year start"), ListColumn] public DateOnly FinancialYearStart { get; set; }
    [Display(Name = "Month (blank = whole year)"), ListColumn] public DateOnly? Month { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Account"), ListColumn] public long? LedgerAccountId { get; set; }
    [Lookup(typeof(Project)), Display(Name = "Project"), ListColumn] public long? ProjectId { get; set; }
    [Lookup(typeof(Organization.Department)), Display(Name = "Department"), ListColumn] public long? DepartmentId { get; set; }
    [Display(Name = "Budget amount (base currency)"), ListColumn] public decimal Amount { get; set; }
    public string DisplayName => Name;
}
