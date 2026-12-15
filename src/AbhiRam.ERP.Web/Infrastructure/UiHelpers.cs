namespace AbhiRam.ERP.Web.Infrastructure;

public static class UiHelpers
{
    /// <summary>Colour for a status value, by meaning rather than by enum.</summary>
    public static string PillClass(object? v) => v?.ToString() switch
    {
        "Active" or "Approved" or "Posted" or "Paid" or "Completed" or "Won" or "Passed" or "Done" or "Released" or "Achieved" or "Accepted" or "Present" or "Resolved" or "Running" or "Published" or "GA" or "Joined" or "Selected" or "Green" => "pill-green",
        "Submitted" or "PendingApproval" or "InProgress" or "Onboarding" or "Probation" or "Planned" or "Assigned" or "CodeReview" or "QA" or "Sent" or "Open" or "Mitigating" or "Scheduled" or "Interview" or "Development" or "InDevelopment" or "Amber" => "pill-blue",
        "Rejected" or "Lost" or "Cancelled" or "Exited" or "Critical" or "Missed" or "Overdue" or "Terminated" or "Declined" or "Absent" or "Red" or "Escalated" => "pill-red",
        "OnHold" or "High" or "AtRisk" or "Notice" or "Reopened" or "Negotiation" or "Proposal" or "Offered" or "WaitingCustomer" => "pill-orange",
        "Founder" or "Intern" => "pill-purple",
        _ => "",
    };
}

public static class Time
{
    /// <summary>A UTC timestamp shown in the company's time zone.</summary>
    public static DateTime Local(DateTime utc) => AbhiRam.ERP.Infrastructure.Identity.CompanyClock.ToLocal(utc);
    /// <summary>A time typed in the company's time zone, stored as UTC.</summary>
    public static DateTime ToUtc(DateTime local) => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), AbhiRam.ERP.Infrastructure.Identity.CompanyClock.Zone);
    /// <summary>"4 min", "2 h", "3 d" style age for lists.</summary>
    public static string Ago(DateTime utc, DateTime nowUtc)
    {
        var d = nowUtc - utc;
        if (d.TotalMinutes < 1) return "now";
        if (d.TotalMinutes < 60) return $"{(int)d.TotalMinutes} min";
        if (d.TotalHours < 24) return $"{(int)d.TotalHours} h";
        if (d.TotalDays < 7) return $"{(int)d.TotalDays} d";
        return Local(utc).ToString("dd MMM");
    }
}
