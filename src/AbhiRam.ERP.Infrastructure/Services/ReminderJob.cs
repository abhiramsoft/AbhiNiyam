using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Compliance;
using AbhiRam.ERP.Domain.Crm;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Domain.Procurement;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Infrastructure.Identity;
using AbhiRam.ERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AbhiRam.ERP.Infrastructure.Services;

/// <summary>Once a day: compliance due dates, contract and subscription renewals, overdue invoices and overdue tasks become notifications.</summary>
public sealed class ReminderJob(IServiceScopeFactory scopes, ILogger<ReminderJob> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        await Task.Delay(TimeSpan.FromSeconds(30), stop);
        while (!stop.IsCancellationRequested)
        {
            try { await RunOnceAsync(stop); }
            catch (Exception ex) when (!stop.IsCancellationRequested) { log.LogError(ex, "Reminder job failed"); }
            await Task.Delay(TimeSpan.FromHours(24), stop);
        }
    }

    public async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();
        var today = clock.Today;
        foreach (var company in await db.Set<Company>().AsNoTracking().ToListAsync(ct))
        {
            db.CompanyOverride = company.Id;
            var notifier = new Notifier(db, clock, new SystemUser(company.Id), new OutboxEmailSender(db, clock));
            var todayKey = $"[{today:yyyy-MM-dd}]";
            async Task Once(string permission, string title, string url)
            {
                var t = $"{title} {todayKey}";
                if (!await db.Set<Notification>().AnyAsync(n => n.CompanyId == company.Id && n.Title == t, ct)) await notifier.NotifyPermissionAsync(permission, t, url, ct: ct);
            }
            foreach (var c in await db.Set<ComplianceItem>().Where(c => c.Status != ComplianceStatus.Done && c.Status != ComplianceStatus.NotApplicable).ToListAsync(ct))
                if (c.DueDate.AddDays(-c.ReminderDays) <= today)
                {
                    if (c.OwnerEmployeeId is { } o) await notifier.NotifyEmployeeAsync(o, $"Compliance due {c.DueDate:dd MMM}: {c.Title}", "/m/ComplianceItem", ct);
                    await Once("Compliance.Approve", $"Compliance due {c.DueDate:dd MMM}: {c.Title}", "/m/ComplianceItem");
                }
            foreach (var k in await db.Set<Contract>().Where(k => k.Status == ContractStatus.Active && k.EndDate != null).ToListAsync(ct))
                if (k.EndDate!.Value.AddDays(-k.RenewalNoticeDays) <= today) await Once("CRM.Approve", $"Contract ends {k.EndDate:dd MMM yyyy}: {k.Title}", "/m/Contract");
            foreach (var s in await db.Set<Subscription>().Where(s => s.IsActive && s.RenewalDate != null && s.RenewalDate <= today.AddDays(7)).ToListAsync(ct))
                await Once("Procurement.Approve", $"Subscription renews {s.RenewalDate:dd MMM}: {s.Name}", "/m/Subscription");
            foreach (var i in await db.Set<Invoice>().Where(i => i.Status == DocStatus.Posted && i.DueDate < today && i.AmountReceived < i.Amount + i.TaxAmount).ToListAsync(ct))
                await Once("Finance.Approve", $"Invoice {i.Number} is overdue since {i.DueDate:dd MMM}", $"/Workflow/Invoice/{i.Id}");
            foreach (var w in await db.Set<WorkItem>().Where(w => w.DueDate < today && w.AssigneeId != null && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled).ToListAsync(ct))
                if (w.DueDate == today.AddDays(-1)) await notifier.NotifyEmployeeAsync(w.AssigneeId, $"Task {w.Key} is overdue", $"/WorkItems/Details/{w.Id}", ct);
        }
    }
}
