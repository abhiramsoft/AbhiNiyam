using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;

namespace AbhiRam.ERP.Domain.Projects;

public enum ProductStage { Idea = 1, Development = 2, Beta = 3, [Display(Name = "Generally available")] GA = 4, Retired = 5 }

public class Product : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(20), ListColumn] public string Code { get; set; } = "";
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [StringLength(200), ListColumn] public string? Summary { get; set; }
    [ListColumn] public ProductStage Stage { get; set; } = ProductStage.Development;
    [Lookup(typeof(Employee)), Display(Name = "Product owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
    [Multiline, StringLength(4000)] public string? Vision { get; set; }
    [Multiline, StringLength(4000), Display(Name = "Capabilities")] public string? Capabilities { get; set; }
    [Multiline, StringLength(2000), Display(Name = "Data privacy notes")] public string? PrivacyNotes { get; set; }
    public string DisplayName => Name;
}

public enum RoadmapStatus { Backlog = 1, Planned = 2, [Display(Name = "In development")] InDevelopment = 3, Released = 4, Dropped = 5 }

public class RoadmapItem : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Product)), Display(Name = "Product"), ListColumn] public long ProductId { get; set; }
    [Required, StringLength(200), ListColumn] public string Title { get; set; } = "";
    [StringLength(20), Display(Name = "Target quarter"), ListColumn] public string? TargetQuarter { get; set; }
    [ListColumn] public Priority Priority { get; set; } = Priority.Medium;
    [ListColumn] public RoadmapStatus Status { get; set; } = RoadmapStatus.Backlog;
    [Lookup(typeof(Release)), Display(Name = "Release")] public long? ReleaseId { get; set; }
    [Multiline, StringLength(4000), Display(Name = "Specification")] public string? Specification { get; set; }
    public string DisplayName => Title;
}

public enum ReleaseStatus { Planned = 1, [Display(Name = "In QA")] InQa = 2, Released = 3, [Display(Name = "Rolled back")] RolledBack = 4 }

public class Release : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Product)), Display(Name = "Product"), ListColumn] public long ProductId { get; set; }
    [Required, StringLength(30), ListColumn] public string Version { get; set; } = "";
    [Display(Name = "Planned date"), ListColumn] public DateOnly? PlannedDate { get; set; }
    [Display(Name = "Released on"), ListColumn] public DateOnly? ReleasedOn { get; set; }
    [ListColumn] public ReleaseStatus Status { get; set; } = ReleaseStatus.Planned;
    [Display(Name = "Open defects at release")] public int? OpenDefects { get; set; }
    [Multiline, StringLength(8000), Display(Name = "Release notes")] public string? Notes { get; set; }
    public string DisplayName => Version;
}

public class ProductFeedback : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Product)), Display(Name = "Product"), ListColumn] public long ProductId { get; set; }
    [Lookup(typeof(Crm.Customer)), Display(Name = "Customer or prospect"), ListColumn] public long? CustomerId { get; set; }
    [Display(Name = "Received on"), ListColumn] public DateOnly ReceivedOn { get; set; }
    [StringLength(50), ListColumn] public string? Channel { get; set; }
    [Required, Multiline, StringLength(4000)] public string Feedback { get; set; } = "";
    [Range(1, 5), ListColumn] public int? Satisfaction { get; set; }
    public string DisplayName => $"Feedback {ReceivedOn:dd MMM yyyy}";
}

public class ProductDemo : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Product)), Display(Name = "Product"), ListColumn] public long ProductId { get; set; }
    [Lookup(typeof(Crm.Customer)), Display(Name = "Audience (customer or prospect)"), ListColumn] public long? CustomerId { get; set; }
    [Display(Name = "Scheduled at (UTC)"), ListColumn] public DateTime ScheduledAtUtc { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "Presenter"), ListColumn] public long? PresenterEmployeeId { get; set; }
    [Display(Name = "Uses synthetic data only"), ListColumn] public bool SyntheticDataOnly { get; set; } = true;
    [Multiline, StringLength(2000)] public string? Outcome { get; set; }
    public string DisplayName => $"Demo {ScheduledAtUtc:dd MMM yyyy}";
}
