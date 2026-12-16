using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Projects;

namespace AbhiRam.ERP.Web.ViewModels;

public sealed class HomeVm
{
    public string Greeting { get; set; } = "";
    public DateOnly Today { get; set; }
    public Employee? Me { get; set; }
    public ReportService.Dashboard? Company { get; set; }
    public List<WorkItem> MyTasks { get; set; } = [];
    public decimal MyHoursThisWeek { get; set; }
    public decimal MyHoursLastWeek { get; set; }
    public int MyOpenCount { get; set; }
    public int MyOverdueCount { get; set; }
    public int MyDoneThisMonth { get; set; }
    public int MyDoneLastMonth { get; set; }
    /// <summary>Hours logged per day this week, Monday first (real timesheet entries).</summary>
    public List<(DateOnly Day, decimal Hours)> MyDays { get; set; } = [];
    public string? MyWeekStatus { get; set; }
    public AttendanceDay? Attendance { get; set; }
    public int InboxCount { get; set; }
    public List<WorkflowService.Pending> Inbox { get; set; } = [];
    public bool CanSeeCompany { get; set; }
}

public sealed record SearchHit(string Kind, string Icon, string Title, string? Detail, string Url);
