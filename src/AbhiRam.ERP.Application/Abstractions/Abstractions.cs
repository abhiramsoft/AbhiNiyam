using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AbhiRam.ERP.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<T> Set<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);
}

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    string? UserId { get; }
    string UserName { get; }
    long? CompanyId { get; }
    long? EmployeeId { get; }
    bool Has(string permission);
}

public interface IClock
{
    DateTime UtcNow { get; }
    /// <summary>Today's date in the company's time zone (IST by default).</summary>
    DateOnly Today { get; }
}

public interface IFileStore
{
    Task<string> SaveAsync(Stream content, string fileName, CancellationToken ct = default);
    Task<Stream> OpenAsync(string path, CancellationToken ct = default);
}

public interface IEmailSender
{
    Task QueueAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
}
