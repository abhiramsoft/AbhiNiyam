using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Banking;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Compliance;
using AbhiRam.ERP.Domain.Crm;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Governance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Payroll;
using AbhiRam.ERP.Domain.Procurement;
using AbhiRam.ERP.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

/// <summary>Read-only management reporting. Every number comes from posted ledger rows or live operational rows; nothing is estimated.</summary>
public sealed class ReportService(IAppDbContext db, IClock clock)
{
    public sealed record AccountBalance(LedgerAccount Account, decimal Debit, decimal Credit)
    {
        public decimal Balance => Account.IsDebitNature ? Debit - Credit : Credit - Debit;
    }

    private IQueryable<JournalLine> PostedLines(DateOnly? start, DateOnly end) =>
        from l in db.Set<JournalLine>()
        join e in db.Set<JournalEntry>() on l.JournalEntryId equals e.Id
        where e.Status == JournalStatus.Posted && e.EntryDate <= end && (start == null || e.EntryDate >= start)
        select l;

    public async Task<List<AccountBalance>> TrialBalanceAsync(DateOnly? from, DateOnly to)
    {
        var sums = await PostedLines(from, to).GroupBy(l => l.LedgerAccountId)
            .Select(g => new { g.Key, Dr = g.Sum(x => x.BaseDebit), Cr = g.Sum(x => x.BaseCredit) }).ToListAsync();
        var accounts = await db.Set<LedgerAccount>().OrderBy(a => a.Code).ToListAsync();
        return accounts.Select(a => { var s = sums.FirstOrDefault(x => x.Key == a.Id); return new AccountBalance(a, s?.Dr ?? 0, s?.Cr ?? 0); })
            .Where(b => b.Debit != 0 || b.Credit != 0).ToList();
    }

    public async Task<(List<AccountBalance> Revenue, List<AccountBalance> Expense, decimal Net)> ProfitAndLossAsync(DateOnly from, DateOnly to)
    {
        var tb = await TrialBalanceAsync(from, to);
        var rev = tb.Where(b => b.Account.Type == AccountType.Revenue).ToList();
        var exp = tb.Where(b => b.Account.Type == AccountType.Expense).ToList();
        return (rev, exp, rev.Sum(r => r.Balance) - exp.Sum(e => e.Balance));
    }

    public async Task<(List<AccountBalance> Assets, List<AccountBalance> Liabilities, List<AccountBalance> Equity, decimal CurrentEarnings)> BalanceSheetAsync(DateOnly asOf)
    {
        var tb = await TrialBalanceAsync(null, asOf);
        var earnings = tb.Where(b => b.Account.Type == AccountType.Revenue).Sum(b => b.Balance) - tb.Where(b => b.Account.Type == AccountType.Expense).Sum(b => b.Balance);
        return (tb.Where(b => b.Account.Type == AccountType.Asset).ToList(), tb.Where(b => b.Account.Type == AccountType.Liability).ToList(),
                tb.Where(b => b.Account.Type == AccountType.Equity).ToList(), earnings);
    }

    public sealed record MonthPoint(DateOnly Month, decimal Revenue, decimal Expense);

    public async Task<List<MonthPoint>> MonthlyAsync(DateOnly start, DateOnly end)
    {
        var rows = await (from l in db.Set<JournalLine>()
                          join e in db.Set<JournalEntry>() on l.JournalEntryId equals e.Id
                          join a in db.Set<LedgerAccount>() on l.LedgerAccountId equals a.Id
                          where e.Status == JournalStatus.Posted && e.EntryDate >= start && e.EntryDate <= end && (a.Type == AccountType.Revenue || a.Type == AccountType.Expense)
                          select new { e.EntryDate, a.Type, l.BaseDebit, l.BaseCredit }).ToListAsync();
        var months = new List<MonthPoint>();
        for (var m = new DateOnly(start.Year, start.Month, 1); m <= end; m = m.AddMonths(1))
        {
            var inMonth = rows.Where(r => r.EntryDate.Year == m.Year && r.EntryDate.Month == m.Month).ToList();
            months.Add(new MonthPoint(m, inMonth.Where(r => r.Type == AccountType.Revenue).Sum(r => r.BaseCredit - r.BaseDebit),
                                         inMonth.Where(r => r.Type == AccountType.Expense).Sum(r => r.BaseDebit - r.BaseCredit)));
        }
        return months;
    }

    public sealed record BankBalance(BankAccount Account, decimal Balance, decimal? BaseBalance);

    /// <summary>Opening balance plus every posted ledger movement on the bank's ledger account since the opening date, in the account's currency.</summary>
    public async Task<List<BankBalance>> BankBalancesAsync(string baseCurrency)
    {
        var accounts = await db.Set<BankAccount>().Where(b => b.IsActive).ToListAsync();
        var result = new List<BankBalance>();
        foreach (var b in accounts)
        {
            var movement = b.LedgerAccountId is null ? 0 : await PostedLines(b.OpeningDate, clock.Today.AddYears(10))
                .Where(l => l.LedgerAccountId == b.LedgerAccountId && l.Currency == b.Currency).SumAsync(l => (decimal?)(l.Debit - l.Credit)) ?? 0;
            var bal = b.OpeningBalance + movement;
            decimal? baseBal = b.Currency == baseCurrency ? bal : await LatestRateAsync(b.Currency, baseCurrency) is { } r ? Math.Round(bal * r, 2) : null;
            result.Add(new BankBalance(b, bal, baseBal));
        }
        return result;
    }

    public async Task<decimal?> LatestRateAsync(string from, string to)
        => await db.Set<ExchangeRate>().Where(r => r.FromCurrency == from && r.ToCurrency == to && r.RateDate <= clock.Today).OrderByDescending(r => r.RateDate).Select(r => (decimal?)r.Rate).FirstOrDefaultAsync();

    public sealed record CapRow(Shareholder Holder, long Shares, decimal Percent, decimal PaidUp);

    public async Task<List<CapRow>> CapTableAsync(DateOnly asOf)
    {
        var entries = await db.Set<ShareholdingEntry>().Where(e => e.EntryDate <= asOf).ToListAsync();
        var holders = await db.Set<Shareholder>().ToListAsync();
        var total = entries.Sum(e => e.SignedShares);
        return holders.Select(h =>
        {
            var mine = entries.Where(e => e.ShareholderId == h.Id).ToList();
            var shares = mine.Sum(e => e.SignedShares);
            return new CapRow(h, shares, total == 0 ? 0 : Math.Round(100m * shares / total, 4), mine.Sum(e => e.SignedShares * e.FaceValue));
        }).Where(r => r.Shares != 0 || entries.Any(e => e.ShareholderId == r.Holder.Id)).OrderByDescending(r => r.Shares).ToList();
    }

    public sealed record UtilRow(string Person, string Project, decimal Hours, decimal Billable, decimal Cost);

    public async Task<List<UtilRow>> UtilizationAsync(DateOnly from, DateOnly to)
    {
        var rows = await db.Set<TimesheetEntry>().Where(t => t.Date >= from && t.Date <= to)
            .Join(db.Set<Employee>(), t => t.EmployeeId, e => e.Id, (t, e) => new { t, e })
            .Join(db.Set<Project>(), x => x.t.ProjectId, p => p.Id, (x, p) => new { x.t, x.e, p })
            .ToListAsync();
        return rows.GroupBy(r => new { r.e.Id, Name = r.e.FullName, r.p.Code, r.e.CostRatePerHour })
            .Select(g => new UtilRow(g.Key.Name, g.Key.Code, g.Sum(x => x.t.Hours), g.Where(x => x.t.Billable).Sum(x => x.t.Hours), g.Sum(x => x.t.Hours) * g.Key.CostRatePerHour))
            .OrderBy(r => r.Person).ThenBy(r => r.Project).ToList();
    }

    public sealed record ProjectHealth(Project Project, int Open, int Overdue, int Done, decimal EstHours, decimal ActualHours, decimal LabourCost, decimal LedgerCost, string Health);

    public async Task<List<ProjectHealth>> ProjectHealthAsync(IQueryable<Project> projects)
    {
        var today = clock.Today;
        var list = await projects.Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.Planned || p.Status == ProjectStatus.OnHold).OrderBy(p => p.Code).ToListAsync();
        var ids = list.Select(p => p.Id).ToList();
        var items = await db.Set<WorkItem>().Where(w => ids.Contains(w.ProjectId)).Select(w => new { w.ProjectId, w.Status, w.DueDate, w.EstimatedHours, w.ActualHours }).ToListAsync();
        var labour = await db.Set<TimesheetEntry>().Where(t => ids.Contains(t.ProjectId)).Join(db.Set<Employee>(), t => t.EmployeeId, e => e.Id, (t, e) => new { t.ProjectId, Cost = t.Hours * e.CostRatePerHour }).ToListAsync();
        var ledger = await (from l in db.Set<JournalLine>() join e in db.Set<JournalEntry>() on l.JournalEntryId equals e.Id join a in db.Set<LedgerAccount>() on l.LedgerAccountId equals a.Id
                            where e.Status == JournalStatus.Posted && l.ProjectId != null && ids.Contains(l.ProjectId.Value) && a.Type == AccountType.Expense
                            select new { l.ProjectId, Amount = l.BaseDebit - l.BaseCredit }).ToListAsync();
        return list.Select(p =>
        {
            var mine = items.Where(i => i.ProjectId == p.Id).ToList();
            var open = mine.Count(i => i.Status is not (WorkItemStatus.Completed or WorkItemStatus.Cancelled));
            var overdue = mine.Count(i => i.DueDate < today && i.Status is not (WorkItemStatus.Completed or WorkItemStatus.Cancelled));
            var ledgerCost = ledger.Where(l => l.ProjectId == p.Id).Sum(l => l.Amount);
            var late = p.ExpectedEndDate < today;
            var over = p.Budget is > 0 && ledgerCost > p.Budget;
            var health = late || over || overdue > 5 ? "Red" : overdue > 0 ? "Amber" : "Green";
            return new ProjectHealth(p, open, overdue, mine.Count(i => i.Status == WorkItemStatus.Completed), mine.Sum(i => i.EstimatedHours), mine.Sum(i => i.ActualHours),
                labour.Where(l => l.ProjectId == p.Id).Sum(l => l.Cost), ledgerCost, health);
        }).ToList();
    }

    public sealed record Alert(string Severity, string Text, string Url);

    public sealed class Dashboard
    {
        public int Employees, Interns, ActiveProjects, CompletedProjects, ActiveCustomers, OpenLeads, PendingLeave, PendingTimesheets;
        public decimal LastPayrollTotal, RevenueThisMonth, ExpenseThisMonth, Receivables, Payables, CashBase, PipelineValue;
        public DateOnly? LastPayrollMonth;
        public List<BankBalance> Banks = [];
        public List<MonthPoint> Months = [];
        public List<ProjectHealth> Projects = [];
        public List<Alert> Alerts = [];
        public Dictionary<string, int> PipelineByStage = [];
        public Dictionary<string, int> AttendanceToday = [];
        public string BaseCurrency = "INR";
        public bool HasLedger;
    }

    public async Task<Dashboard> DashboardAsync(DateOnly from, DateOnly to)
    {
        var today = clock.Today;
        var company = await db.Set<Company>().FirstAsync();
        var d = new Dashboard { BaseCurrency = company.BaseCurrency };
        var current = db.Set<Employee>().Where(e => e.EmploymentStatus != EmploymentStatus.Exited && e.EmploymentStatus != EmploymentStatus.Offered);
        d.Employees = await current.CountAsync(e => e.EmploymentType != EmploymentType.Intern);
        d.Interns = await current.CountAsync(e => e.EmploymentType == EmploymentType.Intern);
        d.ActiveProjects = await db.Set<Project>().CountAsync(p => p.Status == ProjectStatus.Active);
        d.CompletedProjects = await db.Set<Project>().CountAsync(p => p.Status == ProjectStatus.Completed);
        d.ActiveCustomers = await db.Set<Customer>().CountAsync(c => c.IsCustomer);
        d.OpenLeads = await db.Set<Lead>().CountAsync(l => l.Status != LeadStatus.Won && l.Status != LeadStatus.Lost);
        d.PendingLeave = await db.Set<LeaveRequest>().CountAsync(l => l.Status == ApprovalStatus.Submitted);
        d.PendingTimesheets = await db.Set<TimesheetWeek>().CountAsync(w => w.Status == ApprovalStatus.Submitted);
        var lastRun = await db.Set<PayrollRun>().Include(r => r.Lines).Where(r => r.Status != PayrollRunStatus.Rejected).OrderByDescending(r => r.Month).FirstOrDefaultAsync();
        d.LastPayrollTotal = lastRun?.TotalNet ?? 0;
        d.LastPayrollMonth = lastRun?.Month;
        d.HasLedger = await db.Set<JournalEntry>().AnyAsync(e => e.Status == JournalStatus.Posted);
        d.Months = await MonthlyAsync(from, to);
        var thisMonth = d.Months.LastOrDefault(m => m.Month.Year == today.Year && m.Month.Month == today.Month);
        d.RevenueThisMonth = thisMonth?.Revenue ?? 0;
        d.ExpenseThisMonth = thisMonth?.Expense ?? 0;
        var invoices = await db.Set<Invoice>().Where(i => i.Status == DocStatus.Posted).ToListAsync();
        d.Receivables = invoices.Sum(i => Math.Round(i.Outstanding * i.ExchangeRate, 2));
        var bills = await db.Set<VendorBill>().Where(b => b.Status == DocStatus.Posted).ToListAsync();
        d.Payables = bills.Sum(b => Math.Round((b.Amount - b.AmountPaid) * b.ExchangeRate, 2));
        d.Banks = await BankBalancesAsync(company.BaseCurrency);
        d.CashBase = d.Banks.Sum(b => b.BaseBalance ?? 0);
        var opps = await db.Set<Opportunity>().Where(o => o.Stage != LeadStatus.Won && o.Stage != LeadStatus.Lost).ToListAsync();
        d.PipelineValue = opps.Sum(o => o.Value * o.Probability / 100m);
        d.PipelineByStage = (await db.Set<Lead>().GroupBy(l => l.Status).Select(g => new { g.Key, C = g.Count() }).ToListAsync()).ToDictionary(x => x.Key.ToString(), x => x.C);
        d.AttendanceToday = (await db.Set<AttendanceDay>().Where(a => a.Date == today).GroupBy(a => a.Status).Select(g => new { g.Key, C = g.Count() }).ToListAsync()).ToDictionary(x => x.Key.ToString(), x => x.C);
        d.Projects = await ProjectHealthAsync(db.Set<Project>());

        foreach (var i in invoices.Where(i => i.DueDate < today && i.Outstanding > 0)) d.Alerts.Add(new("danger", $"Invoice {i.Number} overdue since {i.DueDate:dd MMM} ({i.Outstanding:N2} {i.Currency})", $"/Workflow/Invoice/{i.Id}"));
        foreach (var p in d.Projects.Where(p => p.Project.ExpectedEndDate < today)) d.Alerts.Add(new("warning", $"{p.Project.Name} is past its expected completion date ({p.Project.ExpectedEndDate:dd MMM yyyy})", $"/Projects/Details/{p.Project.Id}"));
        foreach (var p in d.Projects.Where(p => p.Overdue > 0)) d.Alerts.Add(new("warning", $"{p.Project.Name}: {p.Overdue} overdue task(s)", $"/Projects/Board/{p.Project.Id}"));
        foreach (var c in await db.Set<ComplianceItem>().Where(c => c.Status != ComplianceStatus.Done && c.Status != ComplianceStatus.NotApplicable && c.DueDate <= today.AddDays(30)).OrderBy(c => c.DueDate).ToListAsync())
            d.Alerts.Add(new(c.DueDate < today ? "danger" : "info", $"Compliance: {c.Title} due {c.DueDate:dd MMM yyyy}", $"/m/ComplianceItem/Edit/{c.Id}"));
        foreach (var k in await db.Set<Contract>().Where(k => k.Status == ContractStatus.Active && k.EndDate != null && k.EndDate <= today.AddDays(60)).ToListAsync())
            d.Alerts.Add(new("info", $"Contract renewal: {k.Title} ends {k.EndDate:dd MMM yyyy}", $"/m/Contract/Edit/{k.Id}"));
        if (company.LowCashThreshold > 0 && d.Banks.Count > 0 && d.CashBase < company.LowCashThreshold)
            d.Alerts.Add(new("danger", $"Cash is below the alert level of {company.LowCashThreshold:N0} {company.BaseCurrency}", "/Reports/Banks"));
        var unallocatedInterns = await db.Set<Internship>().Where(i => (i.Status == InternshipStatus.Active || i.Status == InternshipStatus.Onboarding) && i.AllocatedProjectId == null).CountAsync();
        if (unallocatedInterns > 0) d.Alerts.Add(new("warning", $"{unallocatedInterns} intern(s) have no project allocation", "/m/Internship"));
        return d;
    }
}
