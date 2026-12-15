using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;

namespace AbhiRam.ERP.Domain.Organization;

/// <summary>A legal entity. The Indian company is the first row; a US entity would be a second.</summary>
public class Company : AuditableEntity, IHasDisplayName
{
    [Required, StringLength(200), Display(Name = "Legal name"), ListColumn] public string LegalName { get; set; } = "";
    [Required, StringLength(50), Display(Name = "Short name"), ListColumn] public string ShortName { get; set; } = "";
    [StringLength(21), Display(Name = "CIN")] public string? Cin { get; set; }
    [StringLength(10), Display(Name = "PAN")] public string? Pan { get; set; }
    [StringLength(10), Display(Name = "TAN")] public string? Tan { get; set; }
    [StringLength(15), Display(Name = "GSTIN (leave blank if not registered)")] public string? Gstin { get; set; }
    [Required, StringLength(2), Display(Name = "Country code"), ListColumn] public string CountryCode { get; set; } = "IN";
    [Required, StringLength(3), Display(Name = "Base currency"), ListColumn] public string BaseCurrency { get; set; } = Currency.INR;
    [Range(1, 12), Display(Name = "Financial year starts in month")] public int FyStartMonth { get; set; } = 4;
    [Required, StringLength(64), Display(Name = "Time zone")] public string TimeZoneId { get; set; } = "Asia/Kolkata";
    [StringLength(200)] public string? Tagline { get; set; }
    [StringLength(200)] public string? Website { get; set; }
    [Multiline, StringLength(500), Display(Name = "Registered office address")] public string? RegisteredAddress { get; set; }
    [Display(Name = "Stipend pro-rated by calendar days in joining month")] public bool ProrateStipend { get; set; } = true;
    [Display(Name = "Low cash alert below (base currency)")] public decimal LowCashThreshold { get; set; }
    public bool IsActive { get; set; } = true;
    public string DisplayName => ShortName;

    /// <summary>Start date of the financial year that contains <paramref name="date"/>.</summary>
    public DateOnly FinancialYearStart(DateOnly date)
    {
        var start = new DateOnly(date.Year, FyStartMonth, 1);
        return date >= start ? start : start.AddYears(-1);
    }
}

public class Location : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [Display(Name = "Registered office"), ListColumn] public bool IsRegisteredOffice { get; set; }
    [Required, StringLength(200), Display(Name = "Address")] public string AddressLine1 { get; set; } = "";
    [Required, StringLength(100), ListColumn] public string City { get; set; } = "";
    [StringLength(50), ListColumn] public string? State { get; set; }
    [StringLength(12), Display(Name = "Postal code")] public string? PostalCode { get; set; }
    [Required, StringLength(2), Display(Name = "Country code"), ListColumn] public string CountryCode { get; set; } = "IN";
    public string DisplayName => Name;
}

public class BusinessUnit : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [StringLength(300), ListColumn] public string? Description { get; set; }
    public string DisplayName => Name;
}

public class Department : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(20), ListColumn] public string Code { get; set; } = "";
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [Lookup(typeof(Department)), Display(Name = "Parent department"), ListColumn] public long? ParentId { get; set; }
    [Lookup(typeof(BusinessUnit)), Display(Name = "Business unit")] public long? BusinessUnitId { get; set; }
    [Lookup(typeof(CostCenter)), Display(Name = "Cost center")] public long? CostCenterId { get; set; }
    public string DisplayName => Name;
}

public class Team : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [Lookup(typeof(Department)), Display(Name = "Department"), ListColumn] public long? DepartmentId { get; set; }
    public string DisplayName => Name;
}

public class Designation : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [StringLength(10), ListColumn] public string? Grade { get; set; }
    public string DisplayName => Name;
}

public class CostCenter : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(20), ListColumn] public string Code { get; set; } = "";
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    public string DisplayName => $"{Code} {Name}";
}

public class Holiday : CompanyEntity, IHasDisplayName
{
    [Display(Name = "Date"), ListColumn] public DateOnly HolidayDate { get; set; }
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [Lookup(typeof(Location)), Display(Name = "Location (blank = all)"), ListColumn] public long? LocationId { get; set; }
    [Display(Name = "Optional holiday"), ListColumn] public bool IsOptional { get; set; }
    public string DisplayName => $"{HolidayDate:dd MMM yyyy} {Name}";
}

public class Policy : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(150), ListColumn] public string Title { get; set; } = "";
    [StringLength(50), ListColumn] public string? Category { get; set; }
    [StringLength(20), ListColumn] public string? Version { get; set; }
    [Display(Name = "Effective from"), ListColumn] public DateOnly? EffectiveFrom { get; set; }
    [Multiline, StringLength(8000)] public string? Body { get; set; }
    public string DisplayName => Title;
}
