using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Banking;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Organization;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

/// <summary>The only way money reaches the ledger. Entries are balanced in base currency, posted, and never deleted.</summary>
public sealed class PostingService(IAppDbContext db, ICurrentUser user, IClock clock, NumberingService numbers)
{
    public async Task<Company> CompanyAsync() => await db.Set<Company>().FindAsync(user.RequireCompany()) ?? throw new BusinessRuleException("Company not found.");

    public async Task<PostingSettings> SettingsAsync()
        => await db.Set<PostingSettings>().FirstOrDefaultAsync()
           ?? throw new BusinessRuleException("Finance → Posting accounts is not set up yet. Choose the ledger accounts that automatic postings should use.");

    public static long Need(long? accountId, string label)
        => accountId ?? throw new BusinessRuleException($"Finance → Posting accounts has no '{label}' account yet.");

    public async Task<long> BankLedgerAsync(long bankAccountId)
    {
        var bank = await db.FindOrThrow<BankAccount>(bankAccountId);
        return bank.LedgerAccountId ?? throw new BusinessRuleException($"Bank account '{bank.Name}' is not linked to a ledger account.");
    }

    public async Task EnsureOpenPeriodAsync(DateOnly date)
    {
        var locked = await db.Set<AccountingPeriodLock>().MaxAsync(l => (DateOnly?)l.LockedThrough);
        if (locked is { } l && date <= l) throw new BusinessRuleException($"The books are locked up to {l:dd MMM yyyy}. Post this in an open period or ask Finance to unlock.");
    }

    public JournalLine Line(long accountId, string currency, string baseCurrency, decimal debit, decimal credit, decimal rate, DateOnly rateDate, long? projectId = null, string? memo = null)
    {
        var foreign = !string.Equals(currency, baseCurrency, StringComparison.OrdinalIgnoreCase);
        return new JournalLine
        {
            LedgerAccountId = accountId, Currency = currency.ToUpperInvariant(), Debit = debit, Credit = credit,
            ExchangeRate = foreign ? rate : 1m, ExchangeRateDate = foreign ? rateDate : null,
            BaseDebit = FxMath.ToBase(debit, currency, baseCurrency, rate), BaseCredit = FxMath.ToBase(credit, currency, baseCurrency, rate),
            ProjectId = projectId, Memo = memo,
        };
    }

    /// <summary>Creates and posts a balanced entry. Caller saves inside its transaction.</summary>
    public async Task<JournalEntry> PostAsync(DateOnly date, string narration, JournalSource source, long? sourceId, IEnumerable<JournalLine> lines)
    {
        await EnsureOpenPeriodAsync(date);
        var entry = new JournalEntry
        {
            Number = await numbers.NextAsync("JV"), EntryDate = date, Narration = narration, Source = source, SourceId = sourceId,
            Status = JournalStatus.Posted, PostedBy = user.RequireUser(), PostedAtUtc = clock.UtcNow, Lines = lines.Where(l => l.BaseDebit != 0 || l.BaseCredit != 0).ToList(),
        };
        entry.EnsureBalanced();
        db.Set<JournalEntry>().Add(entry);
        return entry;
    }

    /// <summary>Posts a draft manual journal. The poster must not be the person who drafted it.</summary>
    public async Task PostDraftAsync(long journalId)
    {
        user.Require("Finance.Approve");
        var entry = await db.Set<JournalEntry>().Include(e => e.Lines).SingleAsync(e => e.Id == journalId);
        if (entry.Status != JournalStatus.Draft) throw new BusinessRuleException("Only draft entries can be posted.");
        MakerChecker.EnsureDifferent(entry.CreatedBy, user.UserId);
        await EnsureOpenPeriodAsync(entry.EntryDate);
        entry.EnsureBalanced();
        entry.Number = await numbers.NextAsync("JV");
        entry.Status = JournalStatus.Posted;
        entry.PostedBy = user.UserId;
        entry.PostedAtUtc = clock.UtcNow;
        await db.SaveChangesAsync();
    }

    /// <summary>Posted entries are corrected by an equal and opposite entry, never by editing or deleting.</summary>
    public async Task<JournalEntry> ReverseAsync(long journalId, DateOnly date, string reason)
    {
        user.Require("Finance.Approve");
        var original = await db.Set<JournalEntry>().Include(e => e.Lines).SingleAsync(e => e.Id == journalId);
        if (!original.IsPosted) throw new BusinessRuleException("Only posted entries can be reversed.");
        if (original.ReversedById is not null) throw new BusinessRuleException("This entry has already been reversed.");
        var lines = original.Lines.Select(l => new JournalLine
        {
            LedgerAccountId = l.LedgerAccountId, Currency = l.Currency, Debit = l.Credit, Credit = l.Debit, ExchangeRate = l.ExchangeRate,
            ExchangeRateDate = l.ExchangeRateDate, BaseDebit = l.BaseCredit, BaseCredit = l.BaseDebit, ProjectId = l.ProjectId, CostCenterId = l.CostCenterId, Memo = l.Memo,
        });
        var reversal = await PostAsync(date, $"Reversal of {original.Number}: {reason}", JournalSource.Reversal, original.Id, lines);
        reversal.ReversalOfId = original.Id;
        await db.SaveChangesAsync();
        original.ReversedById = reversal.Id;
        await db.SaveChangesAsync();
        return reversal;
    }
}
