using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Banking;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Governance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Procurement;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

/// <summary>
/// Approve-and-post workflows for money documents. Every approval is maker-checker, and every approval of a
/// money document posts one balanced journal in base currency inside a database transaction.
/// </summary>
public sealed class WorkflowService(IAppDbContext db, ICurrentUser user, IClock clock, PostingService posting, NumberingService numbers, INotifier notifier)
{
    public sealed record Pending(string Kind, long Id, string Title, string Detail, string Url, DateTime? SinceUtc);

    /// <summary>Everything waiting on the current user, across modules.</summary>
    public async Task<List<Pending>> InboxAsync(Func<Task<List<Pending>>>? extra = null)
    {
        var me = user.UserId;
        var list = new List<Pending>();
        if (user.Has("Finance.Approve"))
        {
            list.AddRange((await db.Set<ExpenseClaim>().Where(x => x.Status == DocStatus.Submitted && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Expense claim", x.Id, x.Description, $"{x.Amount:N2} {x.Currency}", $"/Workflow/Expense/{x.Id}", x.ModifiedAtUtc)));
            list.AddRange((await db.Set<Invoice>().Where(x => x.Status == DocStatus.Submitted && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Invoice", x.Id, x.Description, $"{x.Total:N2} {x.Currency}", $"/Workflow/Invoice/{x.Id}", x.ModifiedAtUtc)));
            list.AddRange((await db.Set<Receipt>().Where(x => x.Status == DocStatus.Submitted && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Receipt", x.Id, x.Reference ?? "Receipt", $"{x.Amount:N2}", $"/Workflow/Receipt/{x.Id}", x.CreatedAtUtc)));
            list.AddRange((await db.Set<VendorBill>().Where(x => x.Status == DocStatus.Submitted && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Vendor bill", x.Id, x.BillNumber, $"{x.Amount:N2} {x.Currency}", $"/Workflow/VendorBill/{x.Id}", x.CreatedAtUtc)));
            list.AddRange((await db.Set<JournalEntry>().Where(x => x.Status == JournalStatus.Draft && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Journal entry", x.Id, x.Narration, x.EntryDate.ToString("dd MMM yyyy"), $"/Finance/Journal/{x.Id}", x.CreatedAtUtc)));
        }
        if (user.Has("Banking.Approve"))
            list.AddRange((await db.Set<BankTransaction>().Where(x => x.Status == DocStatus.Submitted && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Bank transaction", x.Id, x.Description, $"{x.Type} {x.Amount:N2}", $"/Workflow/BankTransaction/{x.Id}", x.CreatedAtUtc)));
        if (user.Has("Procurement.Approve"))
            list.AddRange((await db.Set<PurchaseOrder>().Where(x => x.Status == DocStatus.Submitted && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Purchase order", x.Id, x.Description, $"{x.Amount:N2} {x.Currency}", $"/Workflow/PurchaseOrder/{x.Id}", x.CreatedAtUtc)));
        if (user.Has("Governance.Approve"))
            list.AddRange((await db.Set<FounderTransaction>().Where(x => x.Status == DocStatus.Submitted && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Founder transaction", x.Id, x.Type.ToString(), $"{x.Amount:N2} {x.Currency}", $"/Workflow/FounderTransaction/{x.Id}", x.CreatedAtUtc)));
        if (user.Has("Recruitment.Approve"))
            list.AddRange((await db.Set<Offer>().Where(x => x.Status == OfferStatus.PendingApproval && x.CreatedBy != me).ToListAsync())
                .Select(x => new Pending("Offer", x.Id, x.CandidateName, $"{x.MonthlyPay:N0} {x.Currency}/month", $"/Workflow/Offer/{x.Id}", x.CreatedAtUtc)));
        if (extra is not null) list.AddRange(await extra());
        return list.OrderBy(p => p.SinceUtc).ToList();
    }

    // ---------- Submit (maker) ----------

    public async Task SubmitAsync(string kind, long id)
    {
        switch (kind)
        {
            case "Expense":
                var e = await db.FindOrThrow<ExpenseClaim>(id);
                if (e.EmployeeId != user.EmployeeId && !user.Has("Finance.Edit")) throw new ForbiddenException();
                Move(e.Status, s => e.Status = s);
                break;
            case "Invoice": user.Require("Finance.Create"); var i = await db.FindOrThrow<Invoice>(id); Move(i.Status, s => i.Status = s); break;
            case "Receipt": user.Require("Finance.Create"); var r = await db.FindOrThrow<Receipt>(id); Move(r.Status, s => r.Status = s); break;
            case "VendorBill": user.Require("Procurement.Create"); var b = await db.FindOrThrow<VendorBill>(id); Move(b.Status, s => b.Status = s); break;
            case "BankTransaction": user.Require("Banking.Create"); var t = await db.FindOrThrow<BankTransaction>(id); Move(t.Status, s => t.Status = s); break;
            case "PurchaseOrder": user.Require("Procurement.Create"); var p = await db.FindOrThrow<PurchaseOrder>(id); Move(p.Status, s => p.Status = s); break;
            case "FounderTransaction": user.Require("Governance.Create"); var f = await db.FindOrThrow<FounderTransaction>(id); Move(f.Status, s => f.Status = s); break;
            case "Offer":
                user.Require("Recruitment.Create");
                var o = await db.FindOrThrow<Offer>(id);
                if (o.Status != OfferStatus.Draft) throw new BusinessRuleException("Only draft offers can be submitted.");
                o.Status = OfferStatus.PendingApproval;
                break;
            default: throw new BusinessRuleException($"Unknown document type {kind}.");
        }
        await db.SaveChangesAsync();
        var perm = kind switch { "BankTransaction" => "Banking.Approve", "PurchaseOrder" => "Procurement.Approve", "FounderTransaction" => "Governance.Approve", "Offer" => "Recruitment.Approve", _ => "Finance.Approve" };
        await notifier.NotifyPermissionAsync(perm, $"{kind} waiting for approval", $"/Workflow/{kind}/{id}", user.UserId);

        static void Move(DocStatus current, Action<DocStatus> set)
        {
            if (current is not (DocStatus.Draft or DocStatus.Rejected)) throw new BusinessRuleException("Only draft or returned documents can be submitted.");
            set(DocStatus.Submitted);
        }
    }

    public async Task RejectAsync(string kind, long id, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new BusinessRuleException("Give a reason for returning it.");
        AuditableEntity doc = kind switch
        {
            "Expense" => await db.FindOrThrow<ExpenseClaim>(id), "Invoice" => await db.FindOrThrow<Invoice>(id), "Receipt" => await db.FindOrThrow<Receipt>(id),
            "VendorBill" => await db.FindOrThrow<VendorBill>(id), "BankTransaction" => await db.FindOrThrow<BankTransaction>(id),
            "PurchaseOrder" => await db.FindOrThrow<PurchaseOrder>(id), "FounderTransaction" => await db.FindOrThrow<FounderTransaction>(id), "Offer" => await db.FindOrThrow<Offer>(id),
            _ => throw new BusinessRuleException($"Unknown document type {kind}."),
        };
        user.Require(kind switch { "BankTransaction" => "Banking.Approve", "PurchaseOrder" => "Procurement.Approve", "FounderTransaction" => "Governance.Approve", "Offer" => "Recruitment.Approve", "Expense" => "Finance.Approve", _ => "Finance.Approve" });
        switch (doc)
        {
            case Offer o: o.Status = OfferStatus.Draft; break;
            default:
                var prop = doc.GetType().GetProperty("Status")!;
                if ((DocStatus)prop.GetValue(doc)! != DocStatus.Submitted) throw new BusinessRuleException("Only documents waiting for approval can be returned.");
                prop.SetValue(doc, DocStatus.Rejected);
                break;
        }
        await db.SaveChangesAsync();
        await notifier.NotifyUserAsync(doc.CreatedBy, $"{kind} returned: {reason}", $"/Workflow/{kind}/{id}");
    }

    // ---------- Approve (checker) ----------

    public async Task ApproveAsync(string kind, long id)
    {
        await using var tx = await db.BeginTransactionAsync();
        switch (kind)
        {
            case "Expense": await ApproveExpenseAsync(id); break;
            case "Invoice": await ApproveInvoiceAsync(id); break;
            case "Receipt": await ApproveReceiptAsync(id); break;
            case "VendorBill": await ApproveBillAsync(id); break;
            case "BankTransaction": await ApproveBankTxnAsync(id); break;
            case "PurchaseOrder": await ApprovePoAsync(id); break;
            case "FounderTransaction": await ApproveFounderTxnAsync(id); break;
            case "Offer": await ApproveOfferAsync(id); break;
            default: throw new BusinessRuleException($"Unknown document type {kind}.");
        }
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    private static void EnsureSubmitted(DocStatus s) { if (s != DocStatus.Submitted) throw new BusinessRuleException("This document is not waiting for approval."); }

    private async Task ApproveExpenseAsync(long id)
    {
        user.Require("Finance.Approve");
        var x = await db.FindOrThrow<ExpenseClaim>(id);
        EnsureSubmitted(x.Status);
        var claimant = await db.FindOrThrow<Employee>(x.EmployeeId);
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        MakerChecker.EnsureDifferent(claimant.UserId, user.UserId);
        var cat = await db.FindOrThrow<ExpenseCategory>(x.ExpenseCategoryId);
        var s = await posting.SettingsAsync(); var c = await posting.CompanyAsync();
        var je = await posting.PostAsync(x.ExpenseDate, $"Expense: {x.Description} ({claimant.FullName})", JournalSource.Expense, x.Id,
        [
            posting.Line(cat.LedgerAccountId ?? throw new BusinessRuleException($"Expense category '{cat.Name}' has no ledger account."), x.Currency, c.BaseCurrency, x.Amount, 0, x.ExchangeRate, x.ExpenseDate, x.ProjectId),
            posting.Line(PostingService.Need(s.EmployeePayableAccountId, "Employee reimbursements payable"), x.Currency, c.BaseCurrency, 0, x.Amount, x.ExchangeRate, x.ExpenseDate),
        ]);
        await db.SaveChangesAsync();
        x.Status = DocStatus.Posted; x.ApprovedBy = user.UserName; x.JournalEntryId = je.Id;
        await notifier.NotifyEmployeeAsync(x.EmployeeId, $"Expense approved: {x.Description}", $"/Workflow/Expense/{x.Id}");
    }

    /// <summary>Pays an approved claim: Employee payable Dr, Bank Cr.</summary>
    public async Task ReimburseAsync(long id, long bankAccountId, DateOnly paidOn, string reference)
    {
        user.Require("Finance.Approve");
        await using var tx = await db.BeginTransactionAsync();
        var x = await db.FindOrThrow<ExpenseClaim>(id);
        if (x.Status != DocStatus.Posted || x.ReimbursedOn is not null) throw new BusinessRuleException("Only approved, unpaid claims can be reimbursed.");
        var s = await posting.SettingsAsync(); var c = await posting.CompanyAsync();
        await posting.PostAsync(paidOn, $"Reimbursement: {x.Description} ({reference})", JournalSource.Bank, x.Id,
        [
            posting.Line(PostingService.Need(s.EmployeePayableAccountId, "Employee reimbursements payable"), x.Currency, c.BaseCurrency, x.Amount, 0, x.ExchangeRate, paidOn),
            posting.Line(await posting.BankLedgerAsync(bankAccountId), x.Currency, c.BaseCurrency, 0, x.Amount, x.ExchangeRate, paidOn, memo: reference),
        ]);
        x.ReimbursedOn = paidOn;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    private async Task ApproveInvoiceAsync(long id)
    {
        user.Require("Finance.Approve");
        var x = await db.FindOrThrow<Invoice>(id);
        EnsureSubmitted(x.Status);
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        var s = await posting.SettingsAsync(); var c = await posting.CompanyAsync();
        x.Number = await numbers.NextAsync("INV");
        var lines = new List<JournalLine>
        {
            posting.Line(PostingService.Need(s.ReceivableAccountId, "Accounts receivable"), x.Currency, c.BaseCurrency, x.Total, 0, x.ExchangeRate, x.InvoiceDate, x.ProjectId),
            posting.Line(PostingService.Need(s.RevenueAccountId, "Revenue"), x.Currency, c.BaseCurrency, 0, x.Amount, x.ExchangeRate, x.InvoiceDate, x.ProjectId),
        };
        if (x.TaxAmount > 0) lines.Add(posting.Line(PostingService.Need(s.TaxPayableAccountId, "Output GST payable"), x.Currency, c.BaseCurrency, 0, x.TaxAmount, x.ExchangeRate, x.InvoiceDate));
        var je = await posting.PostAsync(x.InvoiceDate, $"Invoice {x.Number}: {x.Description}", JournalSource.Invoice, x.Id, lines);
        await db.SaveChangesAsync();
        x.Status = DocStatus.Posted; x.JournalEntryId = je.Id;
    }

    /// <summary>Receipt at the receipt-date rate; the difference from the invoice-date rate goes to exchange gain or loss.</summary>
    private async Task ApproveReceiptAsync(long id)
    {
        user.Require("Finance.Approve");
        var x = await db.FindOrThrow<Receipt>(id);
        EnsureSubmitted(x.Status);
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        var inv = await db.FindOrThrow<Invoice>(x.InvoiceId);
        if (!inv.IsPosted) throw new BusinessRuleException("The invoice must be approved first.");
        if (x.Amount > inv.Outstanding) throw new BusinessRuleException($"Only {inv.Outstanding:N2} {inv.Currency} is outstanding on {inv.Number}.");
        var s = await posting.SettingsAsync(); var c = await posting.CompanyAsync();
        var bank = posting.Line(await posting.BankLedgerAsync(x.BankAccountId), inv.Currency, c.BaseCurrency, x.Amount, 0, x.ExchangeRate, x.ReceivedOn, memo: x.Reference);
        var ar = posting.Line(PostingService.Need(s.ReceivableAccountId, "Accounts receivable"), inv.Currency, c.BaseCurrency, 0, x.Amount, inv.ExchangeRate, inv.InvoiceDate, inv.ProjectId);
        var lines = new List<JournalLine> { bank, ar };
        var diff = bank.BaseDebit - ar.BaseCredit;
        if (diff != 0)
        {
            var fx = PostingService.Need(s.FxGainLossAccountId, "Exchange gain or loss");
            lines.Add(diff > 0 ? posting.Line(fx, c.BaseCurrency, c.BaseCurrency, 0, diff, 1, x.ReceivedOn, memo: "Exchange gain")
                               : posting.Line(fx, c.BaseCurrency, c.BaseCurrency, -diff, 0, 1, x.ReceivedOn, memo: "Exchange loss"));
        }
        var je = await posting.PostAsync(x.ReceivedOn, $"Receipt against {inv.Number}", JournalSource.Receipt, x.Id, lines);
        await db.SaveChangesAsync();
        x.Status = DocStatus.Posted; x.JournalEntryId = je.Id;
        inv.AmountReceived += x.Amount;
    }

    private async Task ApproveBillAsync(long id)
    {
        user.Require("Finance.Approve");
        var x = await db.FindOrThrow<VendorBill>(id);
        EnsureSubmitted(x.Status);
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        var s = await posting.SettingsAsync(); var c = await posting.CompanyAsync();
        var je = await posting.PostAsync(x.BillDate, $"Vendor bill {x.BillNumber}", JournalSource.VendorBill, x.Id,
        [
            posting.Line(x.ExpenseAccountId, x.Currency, c.BaseCurrency, x.Amount, 0, x.ExchangeRate, x.BillDate, x.ProjectId),
            posting.Line(PostingService.Need(s.PayableAccountId, "Accounts payable"), x.Currency, c.BaseCurrency, 0, x.Amount, x.ExchangeRate, x.BillDate),
        ]);
        await db.SaveChangesAsync();
        x.Status = DocStatus.Posted; x.ApprovedBy = user.UserName; x.JournalEntryId = je.Id;
    }

    public async Task PayBillAsync(long id, long bankAccountId, DateOnly paidOn, decimal amount, decimal rate, string reference)
    {
        user.Require("Banking.Approve");
        await using var tx = await db.BeginTransactionAsync();
        var x = await db.FindOrThrow<VendorBill>(id);
        if (!x.IsPosted) throw new BusinessRuleException("Approve the bill before paying it.");
        if (amount <= 0 || amount > x.Amount - x.AmountPaid) throw new BusinessRuleException($"Pay between 0 and {x.Amount - x.AmountPaid:N2} {x.Currency}.");
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        var s = await posting.SettingsAsync(); var c = await posting.CompanyAsync();
        var ap = posting.Line(PostingService.Need(s.PayableAccountId, "Accounts payable"), x.Currency, c.BaseCurrency, amount, 0, x.ExchangeRate, x.BillDate);
        var bank = posting.Line(await posting.BankLedgerAsync(bankAccountId), x.Currency, c.BaseCurrency, 0, amount, rate, paidOn, memo: reference);
        var lines = new List<JournalLine> { ap, bank };
        var diff = bank.BaseCredit - ap.BaseDebit;
        if (diff != 0)
        {
            var fx = PostingService.Need(s.FxGainLossAccountId, "Exchange gain or loss");
            lines.Add(diff > 0 ? posting.Line(fx, c.BaseCurrency, c.BaseCurrency, diff, 0, 1, paidOn, memo: "Exchange loss") : posting.Line(fx, c.BaseCurrency, c.BaseCurrency, 0, -diff, 1, paidOn, memo: "Exchange gain"));
        }
        await posting.PostAsync(paidOn, $"Payment of vendor bill {x.BillNumber} ({reference})", JournalSource.Bank, x.Id, lines);
        x.AmountPaid += amount;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    private async Task ApproveBankTxnAsync(long id)
    {
        user.Require("Banking.Approve");
        var x = await db.FindOrThrow<BankTransaction>(id);
        EnsureSubmitted(x.Status);
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        var bankAcc = await db.FindOrThrow<BankAccount>(x.BankAccountId);
        var counter = x.CounterAccountId ?? throw new BusinessRuleException("Choose the other side account (where the money came from or went to).");
        var c = await posting.CompanyAsync();
        var bankLedger = await posting.BankLedgerAsync(x.BankAccountId);
        var je = await posting.PostAsync(x.TxnDate, x.Description, JournalSource.Bank, x.Id, x.IsInflow
            ? [posting.Line(bankLedger, bankAcc.Currency, c.BaseCurrency, x.Amount, 0, x.ExchangeRate, x.TxnDate, x.ProjectId), posting.Line(counter, bankAcc.Currency, c.BaseCurrency, 0, x.Amount, x.ExchangeRate, x.TxnDate, x.ProjectId)]
            : [posting.Line(counter, bankAcc.Currency, c.BaseCurrency, x.Amount, 0, x.ExchangeRate, x.TxnDate, x.ProjectId), posting.Line(bankLedger, bankAcc.Currency, c.BaseCurrency, 0, x.Amount, x.ExchangeRate, x.TxnDate, x.ProjectId)]);
        await db.SaveChangesAsync();
        x.Status = DocStatus.Posted; x.ApprovedBy = user.UserName; x.JournalEntryId = je.Id;
    }

    private async Task ApprovePoAsync(long id)
    {
        user.Require("Procurement.Approve");
        var x = await db.FindOrThrow<PurchaseOrder>(id);
        EnsureSubmitted(x.Status);
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        x.Number = await numbers.NextAsync("PO");
        x.Status = DocStatus.Approved; x.ApprovedBy = user.UserName;
    }

    private async Task ApproveFounderTxnAsync(long id)
    {
        user.Require("Governance.Approve");
        var x = await db.FindOrThrow<FounderTransaction>(id);
        EnsureSubmitted(x.Status);
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        var s = await posting.SettingsAsync(); var c = await posting.CompanyAsync();
        var bank = await posting.BankLedgerAsync(x.BankAccountId ?? throw new BusinessRuleException("Choose the bank account the money moved through."));
        var (dr, cr) = x.Type switch
        {
            FounderTxnType.CapitalContribution => (bank, PostingService.Need(s.ShareCapitalAccountId, "Share capital")),
            FounderTxnType.LoanIn => (bank, PostingService.Need(s.FounderLoanAccountId, "Founder loans payable")),
            FounderTxnType.LoanRepayment => (PostingService.Need(s.FounderLoanAccountId, "Founder loans payable"), bank),
            FounderTxnType.Remuneration => (PostingService.Need(s.DirectorRemunerationAccountId, "Director remuneration expense"), bank),
            FounderTxnType.Dividend => (PostingService.Need(s.DividendAccountId, "Dividends"), bank),
            FounderTxnType.Reimbursement => (PostingService.Need(s.EmployeePayableAccountId, "Employee reimbursements payable"), bank),
            _ => throw new BusinessRuleException("Unknown type."),
        };
        if (x.Type is FounderTxnType.Dividend && x.ResolutionId is null) throw new BusinessRuleException("A dividend needs a linked board resolution.");
        var holder = await db.FindOrThrow<Shareholder>(x.ShareholderId);
        var je = await posting.PostAsync(x.TxnDate, $"{x.Type}: {holder.FullName}", JournalSource.Capital, x.Id,
            [posting.Line(dr, x.Currency, c.BaseCurrency, x.Amount, 0, x.ExchangeRate, x.TxnDate), posting.Line(cr, x.Currency, c.BaseCurrency, 0, x.Amount, x.ExchangeRate, x.TxnDate)]);
        await db.SaveChangesAsync();
        x.Status = DocStatus.Posted; x.ApprovedBy = user.UserName; x.JournalEntryId = je.Id;
    }

    private async Task ApproveOfferAsync(long id)
    {
        user.Require("Recruitment.Approve");
        var x = await db.FindOrThrow<Offer>(id);
        if (x.Status != OfferStatus.PendingApproval) throw new BusinessRuleException("This offer is not waiting for approval.");
        MakerChecker.EnsureDifferent(x.CreatedBy, user.UserId);
        x.Status = OfferStatus.Approved; x.ApprovedBy = user.UserName;
        await Task.CompletedTask;
    }
}
