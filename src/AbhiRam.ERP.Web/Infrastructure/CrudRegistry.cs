using AbhiRam.ERP.Domain.Banking;
using AbhiRam.ERP.Domain.Compliance;
using AbhiRam.ERP.Domain.Crm;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Governance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Marketing;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Payroll;
using AbhiRam.ERP.Domain.Procurement;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Domain.Support;

namespace AbhiRam.ERP.Web.Infrastructure;

/// <summary>One registered business list: which entity, which permission module guards it, and where it sits in the menu.</summary>
public sealed record CrudEntry(Type Type, string Title, string Singular, string Module, string Section, string Icon, string Description)
{
    public string Key => Type.Name;
    /// <summary>Workflow name for documents that go through approval (see WorkflowService).</summary>
    public string? Workflow { get; init; }
    /// <summary>Employees without the module's View permission can create and see their own rows (EmployeeId = themselves).</summary>
    public bool SelfService { get; init; }
    public bool Singleton { get; init; }
}

public static class CrudRegistry
{
    public static readonly CrudEntry[] All =
    [
        new(typeof(Company), "Company profile", "company", "Organization", "Organization", "building", "Legal entity details, base currency and financial year") { Singleton = true },
        new(typeof(Location), "Locations and branches", "location", "Organization", "Organization", "geo-alt", "Registered office, branches and work locations"),
        new(typeof(BusinessUnit), "Business units", "business unit", "Organization", "Organization", "diagram-2", "Services, products and other business lines"),
        new(typeof(Department), "Departments", "department", "Organization", "Organization", "diagram-3", "Departments and their hierarchy"),
        new(typeof(Team), "Teams", "team", "Organization", "Organization", "people", "Teams inside departments"),
        new(typeof(Designation), "Designations", "designation", "Organization", "Organization", "award", "Job titles and grades"),
        new(typeof(CostCenter), "Cost centers", "cost center", "Organization", "Organization", "bullseye", "Cost centers for budgeting and reporting"),
        new(typeof(Holiday), "Holiday calendar", "holiday", "Organization", "Organization", "calendar-heart", "Company holidays by location"),
        new(typeof(Policy), "Company policies", "policy", "Organization", "Organization", "journal-text", "Policies employees must follow"),

        new(typeof(Employee), "Employees and interns", "employee", "HR", "HR", "person-badge", "Everyone who works for the company, founders included"),
        new(typeof(Internship), "Internships", "internship", "HR", "HR", "mortarboard", "Stipend, mentor, project allocation and conversion"),
        new(typeof(OnboardingItem), "Onboarding items", "onboarding item", "HR", "HR", "list-check", "Onboarding checklist items"),
        new(typeof(AttendanceDay), "Attendance records", "attendance record", "Attendance", "HR", "clock-history", "Daily attendance and corrections"),
        new(typeof(LeaveType), "Leave types", "leave type", "Attendance", "HR", "calendar2-week", "Leave types and yearly entitlement"),
        new(typeof(PerformanceReview), "Performance reviews", "review", "Performance", "HR", "graph-up-arrow", "Weekly, monthly and quarterly reviews"),
        new(typeof(TrainingRecord), "Training and learning", "training record", "Performance", "HR", "book", "Learning plans and completed training"),
        new(typeof(Separation), "Exits and settlements", "separation", "HR", "HR", "box-arrow-right", "Resignations, exit interviews, full and final"),
        new(typeof(EmployeeSalary), "Salaries", "salary", "Payroll", "HR", "cash-stack", "Monthly gross salary with effective dates"),
        new(typeof(StatutoryRule), "Statutory deduction rules", "rule", "Payroll", "HR", "percent", "PF, ESI, PT, TDS rates as data, switched on when applicable"),

        new(typeof(JobOpening), "Job openings", "job opening", "Recruitment", "Recruitment", "megaphone", "Open roles and job descriptions"),
        new(typeof(Candidate), "Candidates", "candidate", "Recruitment", "Recruitment", "person-lines-fill", "Candidate pipeline"),
        new(typeof(Interview), "Interviews", "interview", "Recruitment", "Recruitment", "chat-square-quote", "Interview schedule and feedback"),
        new(typeof(Offer), "Offers", "offer", "Recruitment", "Recruitment", "envelope-paper", "Offers that need approval before they are sent") { Workflow = "Offer" },

        new(typeof(Sprint), "Sprints", "sprint", "Projects", "Projects", "lightning", "Sprint planning"),
        new(typeof(Milestone), "Milestones", "milestone", "Projects", "Projects", "flag", "Milestones and billing points"),
        new(typeof(ProjectRisk), "Risks and issues", "risk", "Projects", "Projects", "exclamation-triangle", "Project risks and issues"),

        new(typeof(Product), "Products", "product", "Products", "Products", "box-seam", "CareConnect, VisionCare, Government AMS and future products"),
        new(typeof(RoadmapItem), "Roadmap and features", "roadmap item", "Products", "Products", "signpost-split", "Product roadmap, features and specifications"),
        new(typeof(Release), "Releases and versions", "release", "Products", "Products", "rocket-takeoff", "Release planning and version history"),
        new(typeof(ProductDemo), "Demos", "demo", "Products", "Products", "easel", "Product demos (synthetic data only)"),
        new(typeof(ProductFeedback), "Customer feedback", "feedback", "Products", "Products", "chat-heart", "Feedback by product and customer"),

        new(typeof(Lead), "Leads", "lead", "CRM", "CRM", "funnel", "Leads and their follow-ups"),
        new(typeof(Customer), "Customers and prospects", "customer", "CRM", "CRM", "buildings", "Accounts in India and the USA"),
        new(typeof(Contact), "Contacts", "contact", "CRM", "CRM", "person-vcard", "People at customers and prospects"),
        new(typeof(Opportunity), "Opportunities", "opportunity", "CRM", "CRM", "trophy", "Sales opportunities and forecast"),
        new(typeof(Activity), "Activities", "activity", "CRM", "CRM", "telephone", "Calls, meetings and follow-ups"),
        new(typeof(Proposal), "Proposals and quotations", "proposal", "CRM", "CRM", "file-earmark-richtext", "Proposals and quotes"),
        new(typeof(Contract), "Contracts", "contract", "CRM", "CRM", "file-earmark-check", "Customer and vendor contracts with renewal reminders"),
        new(typeof(Campaign), "Marketing campaigns", "campaign", "Marketing", "CRM", "broadcast", "LinkedIn, email, website and event campaigns"),
        new(typeof(ContentItem), "Content calendar", "content item", "Marketing", "CRM", "calendar3", "Posts, brochures and case studies"),
        new(typeof(Ticket), "Support tickets", "ticket", "Support", "CRM", "headset", "Customer tickets with SLA"),
        new(typeof(KnowledgeArticle), "Knowledge base", "article", "Support", "CRM", "lightbulb", "Support articles"),

        new(typeof(LedgerAccount), "Chart of accounts", "account", "Finance", "Finance", "list-columns", "Assets, liabilities, equity, revenue, expenses"),
        new(typeof(PostingSettings), "Posting accounts", "posting setup", "Finance", "Finance", "sliders", "Ledger accounts used by automatic postings") { Singleton = true },
        new(typeof(Invoice), "Invoices", "invoice", "Finance", "Finance", "receipt", "Customer invoices in INR or USD") { Workflow = "Invoice" },
        new(typeof(Receipt), "Payment receipts", "receipt", "Finance", "Finance", "cash-coin", "Money received against invoices") { Workflow = "Receipt" },
        new(typeof(ExpenseClaim), "Expense claims", "expense claim", "Finance", "Finance", "wallet2", "Employee and founder expenses") { Workflow = "Expense", SelfService = true },
        new(typeof(ExpenseCategory), "Expense categories", "category", "Finance", "Finance", "tags", "Categories mapped to expense accounts"),
        new(typeof(Budget), "Budgets", "budget", "Finance", "Finance", "pie-chart", "Annual, monthly, project and department budgets"),
        new(typeof(ExchangeRate), "Exchange rates", "rate", "Finance", "Finance", "currency-exchange", "USD to INR rates with dates and sources"),
        new(typeof(AccountingPeriodLock), "Period locks", "lock", "Finance", "Finance", "lock", "Close the books up to a date"),

        new(typeof(BankAccount), "Bank accounts", "bank account", "Banking", "Banking", "bank", "Accounts in India and the USA (no passwords stored)"),
        new(typeof(BankTransaction), "Bank transactions", "transaction", "Banking", "Banking", "arrow-left-right", "Deposits, withdrawals, transfers, charges") { Workflow = "BankTransaction" },

        new(typeof(Vendor), "Vendors", "vendor", "Procurement", "Procurement", "shop", "Vendor register"),
        new(typeof(PurchaseOrder), "Purchase orders", "purchase order", "Procurement", "Procurement", "cart-check", "Purchase requests and orders") { Workflow = "PurchaseOrder" },
        new(typeof(VendorBill), "Vendor bills", "bill", "Procurement", "Procurement", "file-earmark-text", "Bills to pay") { Workflow = "VendorBill" },
        new(typeof(Subscription), "Software subscriptions", "subscription", "Procurement", "Procurement", "cloud-check", "Subscriptions and renewal dates"),

        new(typeof(Shareholder), "Shareholders and directors", "shareholder", "Governance", "Governance", "person-check", "Founders, directors and investors"),
        new(typeof(ShareholdingEntry), "Share register", "share entry", "Governance", "Governance", "journal-bookmark", "Allotments and transfers (ownership % is computed)"),
        new(typeof(FounderTransaction), "Founder capital, loans, pay", "founder transaction", "Governance", "Governance", "piggy-bank", "Capital, loans, remuneration, dividends, reimbursements") { Workflow = "FounderTransaction" },
        new(typeof(BoardMeeting), "Board meetings", "meeting", "Governance", "Governance", "people-fill", "Board and general meetings, minutes"),
        new(typeof(Resolution), "Resolutions", "resolution", "Governance", "Governance", "patch-check", "Board resolutions"),
        new(typeof(ComplianceItem), "Compliance calendar", "compliance item", "Compliance", "Governance", "shield-check", "Filings and deadlines with owners and reminders"),
    ];

    public static CrudEntry? Find(string key) => All.FirstOrDefault(e => string.Equals(e.Key, key, StringComparison.OrdinalIgnoreCase));
    public static CrudEntry? For(Type t) => All.FirstOrDefault(e => e.Type == t);
}
