using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Banking;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Governance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Payroll;
using AbhiRam.ERP.Domain.Procurement;
using AbhiRam.ERP.Infrastructure.Persistence;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class WorkflowDocVm
{
    public string Kind { get; init; } = "";
    public CrudEntry Entry { get; init; } = null!;
    public Entity Doc { get; init; } = null!;
    public string Status { get; init; } = "";
    public List<(string Label, string Value)> Fields { get; init; } = [];
    public bool CanSubmit, CanDecide, CanReimburse, CanPay;
    public decimal Outstanding;
    public string Currency = "INR";
    public List<BankAccount> Banks { get; init; } = [];
    public DateOnly Today;
}

public class WorkflowController(ErpDbContext db, WorkflowService workflow, TimesheetService timesheets, PeopleService people, IClock clock) : ErpController
{
    public static readonly Dictionary<string, Type> Kinds = new()
    {
        ["Expense"] = typeof(ExpenseClaim), ["Invoice"] = typeof(Invoice), ["Receipt"] = typeof(Receipt), ["VendorBill"] = typeof(VendorBill),
        ["BankTransaction"] = typeof(BankTransaction), ["PurchaseOrder"] = typeof(PurchaseOrder), ["FounderTransaction"] = typeof(FounderTransaction), ["Offer"] = typeof(Offer),
    };

    /// <summary>The approvals inbox: money documents plus timesheets, leave, payroll runs and offer letters.</summary>
    public static async Task<List<WorkflowService.Pending>> FullInboxAsync(IAppDbContext db, ICurrentUser me, WorkflowService workflow, TimesheetService timesheets, PeopleService people) =>
        await workflow.InboxAsync(async () =>
        {
            var extra = new List<WorkflowService.Pending>();
            extra.AddRange((await timesheets.PendingAsync()).Select(w => new WorkflowService.Pending("Timesheet", w.Id, $"{w.Employee?.FullName}: week of {w.WeekStart:dd MMM}", $"{w.Entries.Sum(e => e.Hours):0.##} h", "/Timesheets/Approvals", w.SubmittedAtUtc)));
            extra.AddRange((await people.PendingLeave().ToListAsync()).Select(l => new WorkflowService.Pending("Leave", l.Id, $"Leave {l.FromDate:dd MMM} to {l.ToDate:dd MMM}", $"{l.Days} day(s)", "/Leave/Approvals", l.CreatedAtUtc)));
            if (me.Has("Payroll.Approve"))
                extra.AddRange((await db.Set<PayrollRun>().Where(r => r.Status == PayrollRunStatus.Submitted && r.SubmittedBy != me.UserId).ToListAsync())
                    .Select(r => new WorkflowService.Pending("Payroll run", r.Id, $"Payroll {r.Month:MMMM yyyy}", "Needs approval", $"/Payroll/Run/{r.Id}", r.ModifiedAtUtc)));
            if (me.Has("Recruitment.Approve"))
                extra.AddRange((await db.Set<OfferLetter>().Where(r => r.Status == OfferLetterStatus.Draft && (r.ModifiedBy ?? r.CreatedBy) != me.UserId).ToListAsync())
                    .Select(r => new WorkflowService.Pending("Offer letter", r.Id, $"{r.Number} {r.CandidateName}", "Draft to approve as final", $"/OfferLetters/View/{r.Id}", r.ModifiedAtUtc ?? r.CreatedAtUtc)));
            return extra;
        });

    public async Task<IActionResult> Index() => View(await FullInboxAsync(db, Me, workflow, timesheets, people));

    [HttpGet("/Workflow/{kind}/{id:long}")]
    public async Task<IActionResult> Document(string kind, long id)
    {
        if (!Kinds.TryGetValue(kind, out var type)) return NotFound();
        var entry = CrudRegistry.Find(type.Name)!;
        var doc = await EntityMeta.Query(db, type).Cast<Entity>().SingleOrDefaultAsync(e => e.Id == id);
        if (doc is null) return NotFound();
        var mine = doc is AuditableEntity a && a.CreatedBy == Me.UserId;
        if (!Me.Has($"{entry.Module}.View"))
        {
            var owner = type.GetProperty("EmployeeId")?.GetValue(doc) as long?;
            if (!(entry.SelfService && owner == Me.EmployeeId) && !mine) throw new ForbiddenException();
        }
        var fields = new List<(string, string)>();
        foreach (var f in EntityMeta.Fields(type).Where(f => !f.Sensitive || Me.Has("HRSensitive.View")))
        {
            var v = f.Prop.GetValue(doc);
            if (v is null || (v is string s && s.Length == 0)) continue;
            var text = f.LookupType is { } lt && v is long lid ? (await EntityMeta.LookupAsync(db, lt)).GetValueOrDefault(lid, $"#{lid}") : EntityMeta.Format(v);
            fields.Add((f.Label, text));
        }
        foreach (var c in EntityMeta.ComputedListColumns(type)) fields.Add((c.Label, EntityMeta.Format(c.Prop.GetValue(doc))));
        var status = type.GetProperty("Status")?.GetValue(doc);
        var statusName = status?.ToString() ?? "";
        var approvePerm = kind switch { "BankTransaction" => "Banking.Approve", "PurchaseOrder" => "Procurement.Approve", "FounderTransaction" => "Governance.Approve", "Offer" => "Recruitment.Approve", _ => "Finance.Approve" };
        var vm = new WorkflowDocVm
        {
            Kind = kind, Entry = entry, Doc = doc, Status = statusName, Fields = fields, Today = clock.Today,
            CanSubmit = statusName is "Draft" or "Rejected" && (mine || Me.Has($"{entry.Module}.Create")),
            CanDecide = statusName is "Submitted" or "PendingApproval" && Me.Has(approvePerm) && !mine,
            CanReimburse = doc is ExpenseClaim ec && ec.Status == DocStatus.Posted && ec.ReimbursedOn is null && Me.Has("Finance.Approve"),
            CanPay = doc is VendorBill vb && vb.IsPosted && vb.AmountPaid < vb.Amount && Me.Has("Banking.Approve"),
            Banks = await db.Set<BankAccount>().Where(b => b.IsActive).ToListAsync(),
        };
        if (doc is VendorBill bill) { vm.Outstanding = bill.Amount - bill.AmountPaid; vm.Currency = bill.Currency; }
        return View("Document", vm);
    }

    [HttpPost("/Workflow/{kind}/{id:long}/Submit")]
    public Task<IActionResult> Submit(string kind, long id) => Try(() => workflow.SubmitAsync(kind, id), () => Redirect($"/Workflow/{kind}/{id}"), "Submitted for approval.");

    [HttpPost("/Workflow/{kind}/{id:long}/Approve")]
    public Task<IActionResult> Approve(string kind, long id) => Try(() => workflow.ApproveAsync(kind, id), () => Redirect($"/Workflow/{kind}/{id}"), "Approved. Ledger postings were made where needed.");

    [HttpPost("/Workflow/{kind}/{id:long}/Reject")]
    public Task<IActionResult> Reject(string kind, long id, string reason) => Try(() => workflow.RejectAsync(kind, id, reason), () => Redirect($"/Workflow/{kind}/{id}"), "Returned to the submitter.");

    [HttpPost("/Workflow/Expense/{id:long}/Reimburse")]
    public Task<IActionResult> Reimburse(long id, long bankAccountId, DateOnly paidOn, string reference) => Try(() => workflow.ReimburseAsync(id, bankAccountId, paidOn, reference), () => Redirect($"/Workflow/Expense/{id}"), "Reimbursement recorded.");

    [HttpPost("/Workflow/VendorBill/{id:long}/Pay")]
    public Task<IActionResult> Pay(long id, long bankAccountId, DateOnly paidOn, decimal amount, decimal rate, string reference) => Try(() => workflow.PayBillAsync(id, bankAccountId, paidOn, amount, rate, reference), () => Redirect($"/Workflow/VendorBill/{id}"), "Payment recorded.");
}
