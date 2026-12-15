using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;

namespace AbhiRam.ERP.Domain.Banking;

public enum BankAccountType { Current = 1, Savings = 2, [Display(Name = "Fixed deposit")] FixedDeposit = 3, [Display(Name = "Cash in hand")] Cash = 4, [Display(Name = "Foreign currency")] Foreign = 5 }

/// <summary>Never holds online banking passwords or card details: only what identifies the account.</summary>
public class BankAccount : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(100), Display(Name = "Account name"), ListColumn] public string Name { get; set; } = "";
    [Required, StringLength(100), Display(Name = "Bank name"), ListColumn] public string BankName { get; set; } = "";
    [Display(Name = "Account type"), ListColumn] public BankAccountType AccountType { get; set; } = BankAccountType.Current;
    [StringLength(4), Display(Name = "Account number (last 4 digits)"), ListColumn] public string? AccountNumberLast4 { get; set; }
    [StringLength(11), Display(Name = "IFSC or routing number")] public string? BranchCode { get; set; }
    [Required, StringLength(2), Display(Name = "Country"), ListColumn] public string CountryCode { get; set; } = "IN";
    [Required, StringLength(3), ListColumn] public string Currency { get; set; } = Common.Currency.INR;
    [Display(Name = "Opening balance")] public decimal OpeningBalance { get; set; }
    [Display(Name = "Opening balance date")] public DateOnly OpeningDate { get; set; }
    [Lookup(typeof(LedgerAccount)), Display(Name = "Ledger account")] public long? LedgerAccountId { get; set; }
    [ListColumn] public bool IsActive { get; set; } = true;
    public string DisplayName => $"{Name} ({Currency})";
}

public enum BankTxnType { Deposit = 1, Withdrawal = 2, [Display(Name = "Transfer out")] TransferOut = 3, [Display(Name = "Transfer in")] TransferIn = 4, [Display(Name = "Bank charge")] Charge = 5, Interest = 6, Payment = 7 }

public class BankTransaction : CompanyEntity, IPostable, IHasDisplayName
{
    [Lookup(typeof(BankAccount)), Display(Name = "Bank account"), ListColumn] public long BankAccountId { get; set; }
    [Display(Name = "Date"), ListColumn] public DateOnly TxnDate { get; set; }
    [ListColumn] public BankTxnType Type { get; set; }
    [Range(0.01, 1_000_000_000), Display(Name = "Amount (account currency)"), ListColumn] public decimal Amount { get; set; }
    [Display(Name = "Exchange rate to base (1 for INR)")] public decimal ExchangeRate { get; set; } = 1m;
    [Lookup(typeof(LedgerAccount)), Display(Name = "Other side account (income, expense, liability...)")] public long? CounterAccountId { get; set; }
    [Lookup(typeof(Projects.Project)), Display(Name = "Project")] public long? ProjectId { get; set; }
    [Required, StringLength(300), ListColumn] public string Description { get; set; } = "";
    [StringLength(100), Display(Name = "Bank reference"), ListColumn] public string? Reference { get; set; }
    [ListColumn, WorkflowManaged] public DocStatus Status { get; set; }
    [WorkflowManaged, Display(Name = "Reconciled"), ListColumn] public bool IsReconciled { get; set; }
    [WorkflowManaged, Display(Name = "Approved by")] public string? ApprovedBy { get; set; }
    [ScaffoldColumn(false)] public long? JournalEntryId { get; set; }
    public bool IsPosted => Status == DocStatus.Posted;
    public bool IsInflow => Type is BankTxnType.Deposit or BankTxnType.TransferIn or BankTxnType.Interest;
    public string DisplayName => $"{TxnDate:dd MMM} {Description}";
}
