namespace AbhiRam.ERP.Domain.Common;

/// <summary>Foreign key shown as a dropdown of the target entity.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class LookupAttribute(Type target) : Attribute
{
    public Type Target { get; } = target;
}

/// <summary>Column shown in list grids.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ListColumnAttribute : Attribute;

/// <summary>Multi-line text input.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class MultilineAttribute : Attribute;

/// <summary>Field needs the module's Sensitive permission to see; reads are logged.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SensitiveAttribute : Attribute;

/// <summary>Shown but not editable in generic forms (set by workflows).</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class WorkflowManagedAttribute : Attribute;

/// <summary>Text used when the entity appears in a dropdown.</summary>
public interface IHasDisplayName { string DisplayName { get; } }
