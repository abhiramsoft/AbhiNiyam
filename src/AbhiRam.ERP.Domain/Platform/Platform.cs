using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;

namespace AbhiRam.ERP.Domain.Platform;

public class AuditLog : Entity
{
    public long? CompanyId { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public DateTime AtUtc { get; set; }
    [StringLength(100)] public string EntityType { get; set; } = "";
    [StringLength(50)] public string EntityId { get; set; } = "";
    [StringLength(20)] public string Action { get; set; } = "";
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    [StringLength(45)] public string? IpAddress { get; set; }
}

public class DataAccessLog : Entity
{
    public string UserId { get; set; } = "";
    public DateTime AtUtc { get; set; }
    [StringLength(100)] public string EntityType { get; set; } = "";
    [StringLength(50)] public string EntityId { get; set; } = "";
    [StringLength(400)] public string Fields { get; set; } = "";
}

public class LoginHistory : Entity
{
    public string? UserId { get; set; }
    [StringLength(256)] public string UserName { get; set; } = "";
    public DateTime AtUtc { get; set; }
    public bool Succeeded { get; set; }
    [StringLength(50)] public string? FailureReason { get; set; }
    [StringLength(45)] public string? IpAddress { get; set; }
    [StringLength(400)] public string? UserAgent { get; set; }
}

public class Notification : Entity
{
    public long CompanyId { get; set; }
    public string UserId { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
    [StringLength(200)] public string Title { get; set; } = "";
    [StringLength(1000)] public string? Body { get; set; }
    [StringLength(300)] public string? Url { get; set; }
    public bool IsRead { get; set; }
}

public class EmailOutbox : Entity
{
    public DateTime CreatedAtUtc { get; set; }
    [StringLength(256)] public string To { get; set; } = "";
    [StringLength(300)] public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime? SentAtUtc { get; set; }
    public int Attempts { get; set; }
    [StringLength(500)] public string? LastError { get; set; }
}

/// <summary>Gap-free human numbers per company and prefix, e.g. INV-2027-0001.</summary>
public class NumberSequence : Entity
{
    public long CompanyId { get; set; }
    [StringLength(20)] public string Prefix { get; set; } = "";
    public int Year { get; set; }
    public int Next { get; set; } = 1;
    [Timestamp] public byte[]? RowVersion { get; set; }
}

/// <summary>Role → permission grant; roles themselves are ASP.NET Identity roles.</summary>
public class RolePermission
{
    public string RoleId { get; set; } = "";
    [StringLength(150)] public string Permission { get; set; } = "";
}
