namespace AbhiRam.ERP.Application.Abstractions;

public interface INotifier
{
    /// <summary>In-app notification (and queued email) for every user holding the permission.</summary>
    Task NotifyPermissionAsync(string permission, string title, string? url = null, string? excludeUserId = null, CancellationToken ct = default);
    Task NotifyEmployeeAsync(long? employeeId, string title, string? url = null, CancellationToken ct = default);
    Task NotifyUserAsync(string? userId, string title, string? url = null, CancellationToken ct = default);
}
