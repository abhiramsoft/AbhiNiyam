using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class JvLineInput { public long LedgerAccountId { get; set; } public decimal Debit { get; set; } public decimal Credit { get; set; } public long? ProjectId { get; set; } public string? Memo { get; set; } }

public sealed class PeriodVm { public DateOnly From { get; set; } public DateOnly To { get; set; } public string BaseCurrency { get; set; } = "INR"; }

public class FinanceController(IAppDbContext db, PostingService posting, ReportService reports, IClock clock) : ErpController
{
    private async Task<(Company Company, DateOnly FyStart)> FyAsync()
    {
        var c = await posting.CompanyAsync();
        return (c, c.FinancialYearStart(clock.Today));
    }

    public async Task<IActionResult> Journals(DateOnly? from, DateOnly? to, JournalSource? source)
    {
        Require("Finance.View");
        var (_, fy) = await FyAsync();
        var f = from ?? fy; var t = to ?? clock.Today;
        var q = db.Set<JournalEntry>().Include(e => e.Lines).Where(e => e.EntryDate >= f && e.EntryDate <= t);
        if (source is { } s) q = q.Where(e => e.Source == s);
        ViewBag.Period = new PeriodVm { From = f, To = t }; ViewBag.Source = source;
        return View(await q.OrderByDescending(e => e.EntryDate).ThenByDescending(e => e.Id).Take(1000).ToListAsync());
    }

    [HttpGet("/Finance/Journal/{id:long}")]
    public async Task<IActionResult> Journal(long id)
    {
        Require("Finance.View");
        var e = await db.Set<JournalEntry>().Include(x => x.Lines).ThenInclude(l => l.LedgerAccount).SingleOrDefaultAsync(x => x.Id == id);
        if (e is null) return NotFound();
        ViewBag.Projects = await db.Set<Project>().ToDictionaryAsync(p => p.Id, p => p.Code);
        ViewBag.Today = clock.Today;
        return View(e);
    }

    public async Task<IActionResult> NewJournal()
    {
        Require("Finance.Create");
        ViewBag.Accounts = await db.Set<LedgerAccount>().OrderBy(a => a.Code).ToListAsync();
        ViewBag.Projects = await db.Set<Project>().OrderBy(p => p.Code).ToListAsync();
        ViewBag.Today = clock.Today;
        ViewBag.Base = (await posting.CompanyAsync()).BaseCurrency;
        return View();
    }

    /// <summary>Saves a manual journal as a draft; a different person posts it (maker-checker).</summary>
    [HttpPost]
    public async Task<IActionResult> NewJournal(DateOnly date, string narration, string currency, decimal rate, List<JvLineInput> lines)
    {
        Require("Finance.Create");
        long jvId = 0;
        return await Try(async () =>
        {
            var c = await posting.CompanyAsync();
            if (string.IsNullOrWhiteSpace(narration)) throw new BusinessRuleException("Write a narration.");
            if (currency != c.BaseCurrency && rate <= 0) throw new BusinessRuleException("Enter the exchange rate to the base currency.");
            var jl = lines.Where(l => l.LedgerAccountId > 0 && (l.Debit != 0 || l.Credit != 0))
                .Select(l => posting.Line(l.LedgerAccountId, currency, c.BaseCurrency, l.Debit, l.Credit, currency == c.BaseCurrency ? 1 : rate, date, l.ProjectId, l.Memo)).ToList();
            if (jl.Count < 2) throw new BusinessRuleException("A journal needs at least two lines.");
            var e = new JournalEntry { Number = "DRAFT", EntryDate = date, Narration = narration.Trim(), Source = JournalSource.Manual, Status = JournalStatus.Draft, Lines = jl };
            e.EnsureBalanced();
            db.Set<JournalEntry>().Add(e);
            await db.SaveChangesAsync();
            jvId = e.Id;
        }, () => Redirect($"/Finance/Journal/{jvId}"), "Draft journal saved. Another approver posts it.", () => Redirect("/Finance/NewJournal"));
    }

    [HttpPost] public Task<IActionResult> Post(long id) => Try(() => posting.PostDraftAsync(id), () => Redirect($"/Finance/Journal/{id}"), "Journal posted.");

    [HttpPost]
    public async Task<IActionResult> Reverse(long id, DateOnly date, string reason)
    {
        long rid = 0;
        return await Try(async () =>
        {
            if (string.IsNullOrWhiteSpace(reason)) throw new BusinessRuleException("Give a reason for the reversal.");
            await using var tx = await db.BeginTransactionAsync();
            rid = (await posting.ReverseAsync(id, date, reason)).Id;
            await tx.CommitAsync();
        }, () => Redirect($"/Finance/Journal/{rid}"), "Reversal posted.");
    }

    public async Task<IActionResult> TrialBalance(DateOnly? from, DateOnly? to)
    {
        Require("Finance.View");
        var (c, fy) = await FyAsync();
        var vm = new PeriodVm { From = from ?? fy, To = to ?? clock.Today, BaseCurrency = c.BaseCurrency };
        ViewBag.Period = vm;
        return View(await reports.TrialBalanceAsync(vm.From, vm.To));
    }

    public async Task<IActionResult> ProfitAndLoss(DateOnly? from, DateOnly? to)
    {
        Require("Finance.View");
        var (c, fy) = await FyAsync();
        var vm = new PeriodVm { From = from ?? fy, To = to ?? clock.Today, BaseCurrency = c.BaseCurrency };
        ViewBag.Period = vm;
        ViewBag.Months = await reports.MonthlyAsync(vm.From, vm.To);
        return View(await reports.ProfitAndLossAsync(vm.From, vm.To));
    }

    public async Task<IActionResult> BalanceSheet(DateOnly? asOf)
    {
        Require("Finance.View");
        var (c, _) = await FyAsync();
        var vm = new PeriodVm { To = asOf ?? clock.Today, BaseCurrency = c.BaseCurrency };
        ViewBag.Period = vm;
        return View(await reports.BalanceSheetAsync(vm.To));
    }

    public async Task<IActionResult> BudgetVsActual(DateOnly? fy)
    {
        Require("Finance.View");
        var (c, cur) = await FyAsync();
        var start = fy ?? cur; var end = start.AddYears(1).AddDays(-1);
        var budgets = await db.Set<Budget>().Where(b => b.FinancialYearStart == start).ToListAsync();
        var tb = await reports.TrialBalanceAsync(start, end < clock.Today ? end : clock.Today);
        var accounts = await db.Set<LedgerAccount>().ToDictionaryAsync(a => a.Id);
        var rows = budgets.GroupBy(b => b.LedgerAccountId).Select(g =>
        {
            var acct = g.Key is { } k ? accounts.GetValueOrDefault(k) : null;
            var actual = acct is null ? 0 : tb.FirstOrDefault(x => x.Account.Id == acct.Id)?.Balance ?? 0;
            return (Name: acct?.DisplayName ?? string.Join(", ", g.Select(b => b.Name)), Budget: g.Sum(b => b.Amount), Actual: actual);
        }).ToList();
        ViewBag.Fy = start; ViewBag.Base = c.BaseCurrency;
        return View(rows);
    }
}
