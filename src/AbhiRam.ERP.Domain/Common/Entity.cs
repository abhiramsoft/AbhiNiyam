using System.ComponentModel.DataAnnotations;

namespace AbhiRam.ERP.Domain.Common;

/// <summary>Root of every persisted row: surrogate key only.</summary>
public abstract class Entity
{
    [Key, ScaffoldColumn(false)]
    public long Id { get; set; }
}

/// <summary>Adds who/when columns, filled by the audit interceptor, never by the UI.</summary>
public abstract class AuditableEntity : Entity
{
    [ScaffoldColumn(false)] public string CreatedBy { get; set; } = "";
    [ScaffoldColumn(false)] public DateTime CreatedAtUtc { get; set; }
    [ScaffoldColumn(false)] public string? ModifiedBy { get; set; }
    [ScaffoldColumn(false)] public DateTime? ModifiedAtUtc { get; set; }
}

public interface ICompanyOwned { long CompanyId { get; set; } }

public interface ISoftDelete
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAtUtc { get; set; }
    string? DeletedBy { get; set; }
}

/// <summary>Posted financial rows implement this; they can never be edited or deleted once posted.</summary>
public interface IPostable { bool IsPosted { get; } }

/// <summary>Business row that belongs to one legal entity and is soft-deleted.</summary>
public abstract class CompanyEntity : AuditableEntity, ICompanyOwned, ISoftDelete
{
    [ScaffoldColumn(false)] public long CompanyId { get; set; }
    [ScaffoldColumn(false)] public bool IsDeleted { get; set; }
    [ScaffoldColumn(false)] public DateTime? DeletedAtUtc { get; set; }
    [ScaffoldColumn(false)] public string? DeletedBy { get; set; }
    [Timestamp, ScaffoldColumn(false)] public byte[]? RowVersion { get; set; }
}

public sealed class BusinessRuleException(string message) : Exception(message);
public sealed class ForbiddenException(string message = "You do not have permission for this action.") : Exception(message);
