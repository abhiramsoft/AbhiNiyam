using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;

namespace AbhiRam.ERP.Domain.Projects;

public enum ProjectStatus { Planned = 1, Active = 2, [Display(Name = "On hold")] OnHold = 3, Completed = 4, Cancelled = 5 }
public enum Priority { Low = 1, Medium = 2, High = 3, Critical = 4 }
public enum Methodology { Scrum = 1, Kanban = 2, Waterfall = 3, Hybrid = 4 }
public enum ProjectCategory { [Display(Name = "Internal product")] Product = 1, [Display(Name = "Client project")] Client = 2, Internal = 3 }

public class Project : CompanyEntity, IHasDisplayName
{
    [Required, StringLength(20), ListColumn] public string Code { get; set; } = "";
    [Required, StringLength(150), ListColumn] public string Name { get; set; } = "";
    [Multiline, StringLength(4000)] public string? Description { get; set; }
    [ListColumn] public ProjectCategory Category { get; set; } = ProjectCategory.Product;
    [Lookup(typeof(Product)), Display(Name = "Product")] public long? ProductId { get; set; }
    [Lookup(typeof(Crm.Customer)), Display(Name = "Client")] public long? CustomerId { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "Project manager"), ListColumn] public long? ProjectManagerId { get; set; }
    [Lookup(typeof(Employee)), Display(Name = "Technical lead")] public long? TechLeadId { get; set; }
    [Display(Name = "Start date"), ListColumn] public DateOnly? StartDate { get; set; }
    [Display(Name = "Expected completion"), ListColumn] public DateOnly? ExpectedEndDate { get; set; }
    [Display(Name = "Budget (base currency)")] public decimal? Budget { get; set; }
    [Display(Name = "Contract value")] public decimal? ContractValue { get; set; }
    [StringLength(3), Display(Name = "Contract currency")] public string? ContractCurrency { get; set; }
    [ListColumn] public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    [ListColumn] public Priority Priority { get; set; } = Priority.Medium;
    public Methodology Methodology { get; set; } = Methodology.Scrum;
    public List<ProjectMember> Members { get; set; } = [];
    public string DisplayName => $"{Code} {Name}";
}

public enum ProjectRole { [Display(Name = "Project manager")] Manager = 1, [Display(Name = "Tech lead")] TechLead = 2, Developer = 3, QA = 4, [Display(Name = "Business analyst")] Analyst = 5, Intern = 6, Mentor = 7, Viewer = 8 }

public class ProjectMember : CompanyEntity
{
    public long ProjectId { get; set; }
    public Project? Project { get; set; }
    public long EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public ProjectRole Role { get; set; } = ProjectRole.Developer;
    [Range(0, 100)] public int AllocationPercent { get; set; } = 100;
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public bool Billable { get; set; }
}

public enum WorkItemType { Epic = 1, Feature = 2, Story = 3, Task = 4, Subtask = 5, Bug = 6 }
public enum WorkItemStatus
{
    New = 1, Assigned = 2, [Display(Name = "In progress")] InProgress = 3, [Display(Name = "On hold")] OnHold = 4,
    [Display(Name = "Code review")] CodeReview = 5, QA = 6, Completed = 7, Reopened = 8, Cancelled = 9,
}
public enum ReviewStatus { [Display(Name = "Not reviewed")] NotReviewed = 0, Approved = 1, [Display(Name = "Changes requested")] ChangesRequested = 2 }

public class WorkItem : CompanyEntity, IHasDisplayName
{
    [Display(Name = "Task ID")] public string Key { get; set; } = "";
    public long ProjectId { get; set; }
    public Project? Project { get; set; }
    public long? ParentId { get; set; }
    public long? SprintId { get; set; }
    public long? MilestoneId { get; set; }
    public WorkItemType Type { get; set; } = WorkItemType.Task;
    [Required, StringLength(200)] public string Title { get; set; } = "";
    [StringLength(8000)] public string? Description { get; set; }
    [StringLength(4000), Display(Name = "Acceptance criteria")] public string? AcceptanceCriteria { get; set; }
    public long? AssigneeId { get; set; }
    public Employee? Assignee { get; set; }
    public long? ReporterId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public WorkItemStatus Status { get; set; } = WorkItemStatus.New;
    [Range(0, 1000)] public decimal EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public ReviewStatus ReviewStatus { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string DisplayName => $"{Key} {Title}";
    public bool IsOpen => Status is not (WorkItemStatus.Completed or WorkItemStatus.Cancelled);

    private static readonly Dictionary<WorkItemStatus, WorkItemStatus[]> Allowed = new()
    {
        [WorkItemStatus.New] = [WorkItemStatus.Assigned, WorkItemStatus.InProgress, WorkItemStatus.Cancelled],
        [WorkItemStatus.Assigned] = [WorkItemStatus.InProgress, WorkItemStatus.OnHold, WorkItemStatus.Cancelled, WorkItemStatus.New],
        [WorkItemStatus.InProgress] = [WorkItemStatus.CodeReview, WorkItemStatus.QA, WorkItemStatus.OnHold, WorkItemStatus.Completed, WorkItemStatus.Cancelled],
        [WorkItemStatus.OnHold] = [WorkItemStatus.InProgress, WorkItemStatus.Assigned, WorkItemStatus.Cancelled],
        [WorkItemStatus.CodeReview] = [WorkItemStatus.InProgress, WorkItemStatus.QA, WorkItemStatus.Completed],
        [WorkItemStatus.QA] = [WorkItemStatus.InProgress, WorkItemStatus.Completed, WorkItemStatus.Reopened],
        [WorkItemStatus.Completed] = [WorkItemStatus.Reopened],
        [WorkItemStatus.Reopened] = [WorkItemStatus.InProgress, WorkItemStatus.Assigned, WorkItemStatus.Cancelled],
        [WorkItemStatus.Cancelled] = [WorkItemStatus.Reopened],
    };

    public static IReadOnlyList<WorkItemStatus> NextStatuses(WorkItemStatus from) => Allowed[from];

    public void MoveTo(WorkItemStatus to, DateTime nowUtc)
    {
        if (to == Status) return;
        if (!Allowed[Status].Contains(to)) throw new BusinessRuleException($"A task cannot move from {Status} to {to}.");
        Status = to;
        CompletedAtUtc = to == WorkItemStatus.Completed ? nowUtc : null;
    }
}

public class WorkItemComment : CompanyEntity
{
    public long WorkItemId { get; set; }
    public long? AuthorEmployeeId { get; set; }
    [Required, StringLength(4000)] public string Body { get; set; } = "";
}

public enum SprintStatus { Planned = 1, Active = 2, Closed = 3 }

public class Sprint : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Project)), Display(Name = "Project"), ListColumn] public long ProjectId { get; set; }
    [Required, StringLength(100), ListColumn] public string Name { get; set; } = "";
    [Display(Name = "Start"), ListColumn] public DateOnly StartDate { get; set; }
    [Display(Name = "End"), ListColumn] public DateOnly EndDate { get; set; }
    [StringLength(500)] public string? Goal { get; set; }
    [ListColumn] public SprintStatus Status { get; set; } = SprintStatus.Planned;
    public string DisplayName => Name;
}

public enum MilestoneStatus { Planned = 1, [Display(Name = "At risk")] AtRisk = 2, Achieved = 3, Missed = 4 }

public class Milestone : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Project)), Display(Name = "Project"), ListColumn] public long ProjectId { get; set; }
    [Required, StringLength(150), ListColumn] public string Name { get; set; } = "";
    [Display(Name = "Due date"), ListColumn] public DateOnly DueDate { get; set; }
    [ListColumn] public MilestoneStatus Status { get; set; } = MilestoneStatus.Planned;
    [Display(Name = "Billing amount (if milestone-billed)")] public decimal? BillingAmount { get; set; }
    [StringLength(500)] public string? Deliverables { get; set; }
    public string DisplayName => Name;
}

public enum RiskKind { Risk = 1, Issue = 2 }
public enum RiskStatus { Open = 1, Mitigating = 2, Closed = 3 }

public class ProjectRisk : CompanyEntity, IHasDisplayName
{
    [Lookup(typeof(Project)), Display(Name = "Project"), ListColumn] public long ProjectId { get; set; }
    [ListColumn] public RiskKind Kind { get; set; } = RiskKind.Risk;
    [Required, StringLength(200), ListColumn] public string Title { get; set; } = "";
    [ListColumn] public Priority Severity { get; set; } = Priority.Medium;
    [Lookup(typeof(Employee)), Display(Name = "Owner"), ListColumn] public long? OwnerEmployeeId { get; set; }
    [ListColumn] public RiskStatus Status { get; set; } = RiskStatus.Open;
    [Multiline, StringLength(2000)] public string? Mitigation { get; set; }
    public string DisplayName => Title;
}
