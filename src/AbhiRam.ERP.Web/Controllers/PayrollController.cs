using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Banking;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Payroll;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public class PayrollController(IAppDbContext db, PayrollService payroll, IClock clock) : ErpController
{
    public async Task<IActionResult> Index()
    {
        Require("Payroll.View");
        var runs = await db.Set<PayrollRun>().Include(r => r.Lines).ThenInclude(l => l.Employee).OrderByDescending(r => r.Month).ToListAsync();
        ViewBag.Suggested = PayrollService.MonthStart(clock.Today).AddMonths(clock.Today.Day < 20 ? -1 : 0);
        return View(runs);
    }

    [HttpPost]
    public async Task<IActionResult> Generate(string ym)
    {
        if (!DateOnly.TryParseExact(ym + "-01", "yyyy-MM-dd", out var month)) { Fail("Choose a month."); return RedirectToAction(nameof(Index)); }
        try { var run = await payroll.GenerateAsync(month); Success($"Draft run for {run.Month:MMMM yyyy} created with {run.Lines.Count} line(s). Check it, then submit for approval."); return RedirectToAction(nameof(Run), new { id = run.Id }); }
        catch (Domain.Common.BusinessRuleException ex) { Fail(ex.Message); return RedirectToAction(nameof(Index)); }
    }

    public async Task<IActionResult> Run(long id)
    {
        Require("Payroll.View");
        ViewBag.Banks = await db.Set<BankAccount>().Where(b => b.IsActive).ToListAsync();
        ViewBag.Today = clock.Today;
        return View(await payroll.GetAsync(id));
    }

    [HttpPost] public Task<IActionResult> Adjust(long id, long lineId, decimal adjustment, string? reason) => Try(() => payroll.AdjustAsync(lineId, adjustment, reason), () => RedirectToAction(nameof(Run), new { id }), "Adjustment saved.");
    [HttpPost] public Task<IActionResult> Submit(long id) => Try(() => payroll.SubmitAsync(id), () => RedirectToAction(nameof(Run), new { id }), "Submitted. Another founder or approver must approve it.");
    [HttpPost] public Task<IActionResult> Decide(long id, bool approve, string? comment) => Try(() => payroll.DecideAsync(id, approve, comment), () => RedirectToAction(nameof(Run), new { id }), approve ? "Run approved. Record each bank transfer as you make it." : "Run returned to draft.");
    [HttpPost] public Task<IActionResult> Pay(long id, long lineId, long bankAccountId, DateOnly paidOn, string reference) => Try(() => payroll.MarkPaidAsync(lineId, bankAccountId, paidOn, reference), () => RedirectToAction(nameof(Run), new { id }), "Payment recorded and posted to the ledger.");

    public async Task<IActionResult> MyPayslips() => View(await payroll.MyPayslipsAsync());

    public async Task<IActionResult> Payslip(long lineId)
    {
        var line = await db.Set<PayrollRunLine>().Include(l => l.Employee).SingleOrDefaultAsync(l => l.Id == lineId);
        if (line is null) return NotFound();
        if (line.EmployeeId != Me.EmployeeId) Require("Payroll.View");
        var run = await db.FindOrThrow<PayrollRun>(line.PayrollRunId);
        if (line.EmployeeId == Me.EmployeeId && run.Status is not (PayrollRunStatus.Approved or PayrollRunStatus.Paid)) return NotFound();
        ViewBag.Run = run;
        ViewBag.Company = await db.Set<Company>().FindAsync(Me.RequireCompany());
        return View(line);
    }
}
