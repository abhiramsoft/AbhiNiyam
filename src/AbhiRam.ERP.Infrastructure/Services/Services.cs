using System.Net;
using System.Net.Mail;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Infrastructure.Identity;
using AbhiRam.ERP.Infrastructure.Persistence;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AbhiRam.ERP.Infrastructure.Services;

public sealed class Notifier(ErpDbContext db, IClock clock, ICurrentUser user, IEmailSender email) : INotifier
{
    public async Task NotifyPermissionAsync(string permission, string title, string? url = null, string? excludeUserId = null, CancellationToken ct = default)
    {
        var roleIds = db.Set<RolePermission>().Where(p => p.Permission == permission).Select(p => p.RoleId);
        var userIds = await db.UserRoles.Where(r => roleIds.Contains(r.RoleId)).Select(r => r.UserId).Distinct().ToListAsync(ct);
        foreach (var id in userIds.Where(u => u != excludeUserId)) await NotifyUserAsync(id, title, url, ct);
    }

    public async Task NotifyEmployeeAsync(long? employeeId, string title, string? url = null, CancellationToken ct = default)
    {
        if (employeeId is null) return;
        var userId = await db.Users.Where(u => u.EmployeeId == employeeId).Select(u => u.Id).FirstOrDefaultAsync(ct);
        await NotifyUserAsync(userId, title, url, ct);
    }

    public async Task NotifyUserAsync(string? userId, string title, string? url = null, CancellationToken ct = default)
    {
        if (userId is null) return;
        var u = await db.Users.FindAsync([userId], ct);
        if (u is null || !u.IsActive) return;
        db.Set<Notification>().Add(new Notification { CompanyId = u.CompanyId ?? user.CompanyId ?? 0, UserId = userId, Title = title, Url = url, CreatedAtUtc = clock.UtcNow });
        await db.SaveChangesAsync(ct);
        if (!string.IsNullOrEmpty(u.Email)) await email.QueueAsync(u.Email, title, $"<p>{WebUtility.HtmlEncode(title)}</p>" + (url is null ? "" : $"<p>Open AbhiNiyam: {WebUtility.HtmlEncode(url)}</p>"), ct);
    }
}

/// <summary>Writes to an outbox table; the sender job delivers when SMTP is configured, so business transactions never wait on email.</summary>
public sealed class OutboxEmailSender(ErpDbContext db, IClock clock) : IEmailSender
{
    public async Task QueueAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        db.Set<EmailOutbox>().Add(new EmailOutbox { To = to, Subject = subject, Body = htmlBody, CreatedAtUtc = clock.UtcNow });
        await db.SaveChangesAsync(ct);
    }
}

public sealed class EmailSenderJob(IServiceScopeFactory scopes, IConfiguration config, ILogger<EmailSenderJob> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        var host = config["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host)) { log.LogInformation("Smtp:Host is not set; emails stay in the outbox."); return; }
        while (!stop.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();
                var batch = await db.Set<EmailOutbox>().Where(m => m.SentAtUtc == null && m.Attempts < 5).OrderBy(m => m.Id).Take(20).ToListAsync(stop);
                using var smtp = new SmtpClient(host, config.GetValue("Smtp:Port", 587)) { EnableSsl = true, Credentials = new NetworkCredential(config["Smtp:User"], config["Smtp:Password"]) };
                foreach (var m in batch)
                {
                    try
                    {
                        await smtp.SendMailAsync(new MailMessage(config["Smtp:From"] ?? config["Smtp:User"]!, m.To, m.Subject, m.Body) { IsBodyHtml = true }, stop);
                        m.SentAtUtc = DateTime.UtcNow;
                    }
                    catch (Exception ex) { m.Attempts++; m.LastError = ex.Message[..Math.Min(500, ex.Message.Length)]; }
                }
                await db.SaveChangesAsync(stop);
            }
            catch (Exception ex) when (!stop.IsCancellationRequested) { log.LogError(ex, "Email sender failed"); }
            await Task.Delay(TimeSpan.FromMinutes(1), stop);
        }
    }
}

public sealed class LocalFileStore(IConfiguration config) : IFileStore
{
    private string Root => Path.GetFullPath(config["Storage:LocalPath"] ?? Path.Combine(AppContext.BaseDirectory, "App_Data", "files"));

    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken ct = default)
    {
        var rel = Path.Combine(DateTime.UtcNow.ToString("yyyy/MM"), $"{Guid.NewGuid():N}{Path.GetExtension(fileName).ToLowerInvariant()}");
        var full = Path.Combine(Root, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await using var f = File.Create(full);
        await content.CopyToAsync(f, ct);
        return rel.Replace('\\', '/');
    }

    public Task<Stream> OpenAsync(string path, CancellationToken ct = default)
    {
        var full = Path.GetFullPath(Path.Combine(Root, path));
        if (!full.StartsWith(Root, StringComparison.Ordinal)) throw new UnauthorizedAccessException();
        return Task.FromResult<Stream>(File.OpenRead(full));
    }
}

/// <summary>Private Blob container; files are only ever served through the app after a permission check.</summary>
public sealed class BlobFileStore(IConfiguration config) : IFileStore
{
    private BlobContainerClient Container => new(config["Storage:BlobConnection"], config["Storage:BlobContainer"] ?? "documents");

    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken ct = default)
    {
        var name = $"{DateTime.UtcNow:yyyy/MM}/{Guid.NewGuid():N}{Path.GetExtension(fileName).ToLowerInvariant()}";
        await Container.CreateIfNotExistsAsync(cancellationToken: ct);
        await Container.UploadBlobAsync(name, content, ct);
        return name;
    }

    public async Task<Stream> OpenAsync(string path, CancellationToken ct = default) => await Container.GetBlobClient(path).OpenReadAsync(cancellationToken: ct);
}
