using AbhiRam.ERP.Application.Abstractions;

namespace AbhiRam.ERP.Web.Infrastructure;

public sealed record NavItem(string Title, string Url, string Icon, string? Permission = null, bool SelfService = false);
public sealed record NavSection(string Title, string Icon, List<NavItem> Items)
{
    /// <summary>Heading the sidebar shows above this section.</summary>
    public string Group { get; init; } = "";
}

/// <summary>Sidebar: shows only what the user may open. The server still checks every request.</summary>
public static class Nav
{
    private static NavItem R(string key) { var e = CrudRegistry.Find(key)!; return new NavItem(e.Title, $"/m/{e.Key}", e.Icon, $"{e.Module}.View", e.SelfService); }

    public static List<NavSection> Build(ICurrentUser user)
    {
        var sections = new List<NavSection>
        {
            new("My work", "person-workspace", [
                new("My tasks", "/WorkItems/My", "check2-square", null, true), new("My timesheet", "/Timesheets", "stopwatch", null, true),
                new("Attendance", "/Attendance", "fingerprint", null, true), new("Leave", "/Leave", "calendar2-week", null, true),
                new("My expenses", "/m/ExpenseClaim", "wallet2", null, true), new("My payslips", "/Payroll/MyPayslips", "file-earmark-person", null, true),
                new("Approvals inbox", "/Workflow", "inbox", null, true)]) { Group = "Workspace" },
            new("Organization", "building", [R("Company"), new("Org chart", "/Organization/Chart", "diagram-3-fill", "Organization.View"), R("Location"), R("BusinessUnit"), R("Department"), R("Team"), R("Designation"), R("CostCenter"), R("Holiday"), R("Policy")]) { Group = "People" },
            new("HR", "people", [R("Employee"), R("Internship"), new("Onboarding tracker", "/Onboarding", "list-check", "HR.View"), R("AttendanceDay"), new("Leave approvals", "/Leave/Approvals", "calendar-check", null, true), R("LeaveType"),
                new("Payroll and stipend runs", "/Payroll", "cash-coin", "Payroll.View"), R("EmployeeSalary"), R("StatutoryRule"), R("PerformanceReview"), R("TrainingRecord"), R("Separation")]) { Group = "People" },
            new("Recruitment", "person-plus", [R("JobOpening"), R("Candidate"), R("Interview"), R("Offer"), new("Offer letters", "/OfferLetters", "file-earmark-text", "Recruitment.View")]) { Group = "People" },
            new("Projects", "kanban", [new("All projects", "/Projects", "kanban", null, true), new("Timesheet approvals", "/Timesheets/Approvals", "clipboard-check", null, true), R("Sprint"), R("Milestone"), R("ProjectRisk"), new("Import task plan", "/Import", "file-earmark-spreadsheet", "Projects.Create")]) { Group = "Delivery" },
            new("Products", "box-seam", [new("Product portfolio", "/Products", "grid-3x3-gap", "Products.View"), R("Product"), R("RoadmapItem"), R("Release"), R("ProductDemo"), R("ProductFeedback")]) { Group = "Delivery" },
            new("CRM", "funnel", [new("Sales pipeline", "/Crm/Pipeline", "bar-chart-steps", "CRM.View"), R("Lead"), R("Customer"), R("Contact"), R("Opportunity"), R("Activity"), R("Proposal"), R("Contract"), R("Campaign"), R("ContentItem"), R("Ticket"), R("KnowledgeArticle")]) { Group = "Business" },
            new("Finance", "currency-rupee", [new("Journal entries", "/Finance/Journals", "journal-text", "Finance.View"), R("Invoice"), R("Receipt"), R("ExpenseClaim") with { SelfService = false }, R("ExpenseCategory"), R("Budget"), R("LedgerAccount"), R("PostingSettings"), R("ExchangeRate"), R("AccountingPeriodLock"),
                new("Trial balance", "/Finance/TrialBalance", "table", "Finance.View"), new("Profit and loss", "/Finance/ProfitAndLoss", "graph-up", "Finance.View"), new("Balance sheet", "/Finance/BalanceSheet", "layout-split", "Finance.View"), new("Budget vs actual", "/Finance/BudgetVsActual", "bar-chart", "Finance.View")]) { Group = "Money" },
            new("Banking", "bank", [new("Cash position", "/Reports/Banks", "safe", "Banking.View"), R("BankAccount"), R("BankTransaction")]) { Group = "Money" },
            new("Procurement", "cart", [R("Vendor"), R("PurchaseOrder"), R("VendorBill"), R("Subscription")]) { Group = "Money" },
            new("Governance", "shield-check", [new("Cap table", "/Reports/CapTable", "pie-chart-fill", "Governance.View"), R("Shareholder"), R("ShareholdingEntry"), R("FounderTransaction"), R("BoardMeeting"), R("Resolution"), R("ComplianceItem")]) { Group = "Company" },
            new("Documents", "folder2-open", [new("Document library", "/Documents", "folder2-open", "Documents.View"), new("Offer letters", "/OfferLetters", "file-earmark-text", "Recruitment.View"), new("Company letters", "/Letters", "envelope-paper", "HR.View")]) { Group = "Company" },
            new("Reports", "graph-up-arrow", [new("Report catalogue", "/Reports", "collection", "Reports.View"), new("Project health", "/Reports/Projects", "heart-pulse", "Projects.View"), new("Utilization", "/Reports/Utilization", "speedometer2", "Timesheets.View")]) { Group = "Company" },
            new("Administration", "gear", [new("Users", "/Admin/Users", "people", "Admin.View"), new("Roles and permissions", "/Admin/Roles", "shield-lock", "Admin.View"), new("Audit log", "/Admin/Audit", "clock-history", "Admin.View"), new("Login history", "/Admin/Logins", "box-arrow-in-right", "Admin.View"), new("Email outbox", "/Admin/Outbox", "envelope", "Admin.View")]) { Group = "Company" },
        };
        return sections.Select(s => s with { Items = s.Items.Where(i => i.Permission is null || user.Has(i.Permission) || i.SelfService).DistinctBy(i => i.Url).ToList() })
            .Where(s => s.Items.Count > 0).ToList();
    }
}
