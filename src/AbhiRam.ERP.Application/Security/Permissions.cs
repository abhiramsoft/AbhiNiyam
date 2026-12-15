namespace AbhiRam.ERP.Application.Security;

/// <summary>Permission catalogue. A permission is "Module.Action"; roles are editable bundles of these.</summary>
public static class Permissions
{
    public static class Actions
    {
        public const string View = "View", Create = "Create", Edit = "Edit", Delete = "Delete", Approve = "Approve", Export = "Export", Manage = "Manage";
        public static readonly string[] All = [View, Create, Edit, Delete, Approve, Export, Manage];
    }

    public sealed record Module(string Key, string Name, string Description);

    public static readonly Module[] Modules =
    [
        new("Dashboard", "Founder dashboard", "Company-wide KPIs, finance and alerts"),
        new("Organization", "Organization", "Company, locations, departments, designations, policies"),
        new("HR", "Employees and interns", "Employee records, internships, onboarding, separations"),
        new("HRSensitive", "Sensitive HR data", "PAN, bank details, salary, date of birth (reads are logged)"),
        new("Attendance", "Attendance and leave", "Team attendance, leave approvals, leave types, holidays"),
        new("Performance", "Performance and training", "Reviews, goals, training records"),
        new("Recruitment", "Recruitment", "Openings, candidates, interviews, offers"),
        new("Payroll", "Payroll and stipends", "Salary, stipend runs, statutory rules, payments"),
        new("Projects", "Projects and delivery", "All projects (members always see their own), sprints, milestones, risks"),
        new("Timesheets", "Timesheets", "Approve and view everyone's timesheets"),
        new("Products", "Products", "Product workspaces, roadmap, releases, demos, feedback"),
        new("CRM", "CRM and sales", "Leads, customers, opportunities, proposals, contracts"),
        new("Marketing", "Marketing", "Campaigns and content calendar"),
        new("Support", "Customer support", "Tickets and knowledge base"),
        new("Finance", "Finance and accounting", "Ledger, journals, invoices, expenses, budgets, exchange rates"),
        new("Banking", "Banking and cash", "Bank accounts, transactions, reconciliation"),
        new("Governance", "Shareholding and board", "Shareholders, cap table, founder capital and loans, board meetings"),
        new("Compliance", "Compliance", "Compliance calendar"),
        new("Documents", "Documents", "Company document library (confidential documents need Manage)"),
        new("Procurement", "Procurement", "Vendors, purchase orders, vendor bills, subscriptions"),
        new("Reports", "Reports", "Management reports and exports"),
        new("Admin", "Administration", "Users, roles, permissions, audit log"),
    ];

    public static string For(string module, string action) => $"{module}.{action}";

    public static IEnumerable<string> All => Modules.SelectMany(m => Actions.All.Select(a => For(m.Key, a)));
}

public static class Roles
{
    public const string Founder = "Founder", Director = "Director", Ceo = "CEO", Administrator = "Administrator", HrManager = "HR Manager",
        FinanceManager = "Finance Manager", ProjectManager = "Project Manager", TechLead = "Technical Lead", Developer = "Developer",
        QaEngineer = "QA Engineer", BusinessAnalyst = "Business Analyst", SalesManager = "Sales Manager", MarketingExecutive = "Marketing Executive",
        Intern = "Intern", Employee = "Employee";

    public static readonly string[] All = [Founder, Director, Ceo, Administrator, HrManager, FinanceManager, ProjectManager, TechLead, Developer, QaEngineer, BusinessAnalyst, SalesManager, MarketingExecutive, Intern, Employee];

    private static IEnumerable<string> P(string module, params string[] actions) => actions.Select(a => Permissions.For(module, a));
    private static IEnumerable<string> Full(params string[] modules) => modules.SelectMany(m => P(m, Permissions.Actions.All));
    private const string V = Permissions.Actions.View, C = Permissions.Actions.Create, E = Permissions.Actions.Edit, A = Permissions.Actions.Approve, X = Permissions.Actions.Export;

    /// <summary>Seeded defaults; founders can change every grant from Administration → Roles.</summary>
    public static IReadOnlyDictionary<string, string[]> Defaults { get; } = new Dictionary<string, string[]>
    {
        [Founder] = Permissions.All.ToArray(),
        [Director] = Permissions.All.ToArray(),
        [Ceo] = Permissions.Modules.SelectMany(m => P(m.Key, V, A, X)).ToArray(),
        [Administrator] = Full("Admin", "Organization").Concat(P("Documents", V, C, E)).ToArray(),
        [HrManager] = Full("HR", "HRSensitive", "Attendance", "Performance", "Recruitment").Concat(P("Payroll", V, C, E, X)).Concat(P("Organization", V, C, E)).Concat(P("Documents", V, C, E)).Concat(P("Compliance", V, C, E)).Concat(P("Reports", V, X)).ToArray(),
        [FinanceManager] = Full("Finance", "Banking", "Payroll", "Procurement").Concat(P("HRSensitive", V)).Concat(P("Governance", V)).Concat(P("Compliance", V, C, E)).Concat(P("Reports", V, X)).Concat(P("Dashboard", V)).Concat(P("Documents", V, C)).ToArray(),
        [ProjectManager] = Full("Projects", "Timesheets").Concat(P("Products", V, C, E, A)).Concat(P("HR", V)).Concat(P("Attendance", V, A)).Concat(P("Performance", V, C, E)).Concat(P("Recruitment", V, C)).Concat(P("Reports", V)).Concat(P("Documents", V, C)).ToArray(),
        [TechLead] = P("Projects", V, C, E).Concat(P("Timesheets", V, A)).Concat(P("Products", V, C, E)).Concat(P("Performance", V, C, E)).Concat(P("Support", V, C, E)).Concat(P("Documents", V, C)).ToArray(),
        [Developer] = P("Products", V).Concat(P("Support", V, E)).Concat(P("Documents", V)).ToArray(),
        [QaEngineer] = P("Products", V).Concat(P("Support", V, E)).Concat(P("Documents", V)).ToArray(),
        [BusinessAnalyst] = P("Products", V, C, E).Concat(P("CRM", V)).Concat(P("Documents", V, C)).ToArray(),
        [SalesManager] = Full("CRM").Concat(P("Marketing", V)).Concat(P("Products", V)).Concat(P("Reports", V)).Concat(P("Documents", V, C)).ToArray(),
        [MarketingExecutive] = P("Marketing", V, C, E, X).Concat(P("CRM", V, C)).Concat(P("Products", V)).ToArray(),
        [Intern] = P("Products", V).ToArray(),
        [Employee] = P("Products", V).Concat(P("Documents", V)).ToArray(),
    };
}
