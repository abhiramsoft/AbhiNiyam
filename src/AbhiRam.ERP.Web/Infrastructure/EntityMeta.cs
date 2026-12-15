using System.ComponentModel.DataAnnotations;
using System.Reflection;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Infrastructure;

public sealed class FieldMeta
{
    public required PropertyInfo Prop { get; init; }
    public string Name => Prop.Name;
    public required string Label { get; init; }
    public required string Kind { get; init; }
    public bool Required { get; init; }
    public bool WorkflowManaged { get; init; }
    public bool Sensitive { get; init; }
    public bool ListColumn { get; init; }
    public Type? LookupType { get; init; }
    public int? MaxLength { get; init; }
    public Type ValueType => Nullable.GetUnderlyingType(Prop.PropertyType) ?? Prop.PropertyType;
}

/// <summary>Reflection over domain entities: which fields to show, how to edit them, and how to label lookups.</summary>
public static class EntityMeta
{
    private static readonly HashSet<string> CurrencyFields = ["Currency", "BaseCurrency", "StipendCurrency", "FromCurrency", "ToCurrency", "ValueCurrency", "ContractCurrency", "BillingCurrency"];

    public static List<FieldMeta> Fields(Type t) => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.CanWrite && p.SetMethod!.IsPublic && p.GetCustomAttribute<ScaffoldColumnAttribute>()?.Scaffold != false && IsScalar(p.PropertyType))
        .Select(p => new FieldMeta
        {
            Prop = p,
            Label = p.GetCustomAttribute<DisplayAttribute>()?.Name ?? Humanize(p.Name),
            Kind = KindOf(p),
            Required = p.GetCustomAttribute<RequiredAttribute>() is not null || (p.PropertyType.IsValueType && Nullable.GetUnderlyingType(p.PropertyType) is null && p.PropertyType != typeof(bool) && p.GetCustomAttribute<LookupAttribute>() is not null),
            WorkflowManaged = p.GetCustomAttribute<WorkflowManagedAttribute>() is not null,
            Sensitive = p.GetCustomAttribute<SensitiveAttribute>() is not null,
            ListColumn = p.GetCustomAttribute<ListColumnAttribute>() is not null,
            LookupType = p.GetCustomAttribute<LookupAttribute>()?.Target,
            MaxLength = p.GetCustomAttribute<StringLengthAttribute>()?.MaximumLength,
        }).ToList();

    /// <summary>Computed columns worth listing (e.g. leave days) that have no setter.</summary>
    public static List<(string Name, string Label, PropertyInfo Prop)> ComputedListColumns(Type t) => t.GetProperties()
        .Where(p => !p.CanWrite && p.GetCustomAttribute<ListColumnAttribute>() is not null)
        .Select(p => (p.Name, p.GetCustomAttribute<DisplayAttribute>()?.Name ?? Humanize(p.Name), p)).ToList();

    private static bool IsScalar(Type t)
    {
        var u = Nullable.GetUnderlyingType(t) ?? t;
        return u.IsPrimitive || u.IsEnum || u == typeof(string) || u == typeof(decimal) || u == typeof(DateOnly) || u == typeof(DateTime);
    }

    private static string KindOf(PropertyInfo p)
    {
        var t = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
        if (p.GetCustomAttribute<LookupAttribute>() is not null) return "lookup";
        if (CurrencyFields.Contains(p.Name) && t == typeof(string)) return "currency";
        if (t == typeof(string)) return p.GetCustomAttribute<MultilineAttribute>() is not null ? "textarea" : "text";
        if (t == typeof(bool)) return "bool";
        if (t.IsEnum) return "enum";
        if (t == typeof(DateOnly)) return "date";
        if (t == typeof(DateTime)) return "datetime";
        return "number";
    }

    public static string Humanize(string name) => System.Text.RegularExpressions.Regex.Replace(name, "(?<=[a-z])([A-Z])", " $1");

    public static string EnumLabel(object? value)
    {
        if (value is null) return "";
        var member = value.GetType().GetMember(value.ToString()!).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? Humanize(value.ToString()!);
    }

    public static IEnumerable<SelectListItem> EnumOptions(Type enumType, object? selected) =>
        Enum.GetValues(enumType).Cast<object>().Select(v => new SelectListItem(EnumLabel(v), v.ToString(), Equals(v, selected)));

    public static IQueryable<object> Query(ErpDbContext db, Type t) =>
        (IQueryable<object>)typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!.MakeGenericMethod(t).Invoke(db, null)!;

    public static async Task<Dictionary<long, string>> LookupAsync(ErpDbContext db, Type t)
    {
        var rows = await Query(db, t).AsNoTracking().ToListAsync();
        return rows.Cast<Entity>().ToDictionary(e => e.Id, e => e is IHasDisplayName d ? d.DisplayName : $"#{e.Id}");
    }

    public static string Format(object? v) => v switch
    {
        null => "",
        bool b => b ? "Yes" : "No",
        DateOnly d => d.ToString("dd MMM yyyy"),
        DateTime dt => AbhiRam.ERP.Infrastructure.Identity.CompanyClock.ToLocal(dt).ToString("dd MMM yyyy HH:mm"),
        decimal m => m.ToString("#,##0.##"),
        Enum e => EnumLabel(e),
        _ => v.ToString() ?? "",
    };

    public static string? InputValue(FieldMeta f, object? v) => v switch
    {
        null => null,
        DateOnly d => d.ToString("yyyy-MM-dd"),
        DateTime dt => dt.ToString("yyyy-MM-ddTHH:mm"),
        decimal m => m.ToString(System.Globalization.CultureInfo.InvariantCulture),
        _ => v.ToString(),
    };
}
