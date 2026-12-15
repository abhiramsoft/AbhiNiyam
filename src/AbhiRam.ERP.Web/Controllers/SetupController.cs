using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Security;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Banking;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Governance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Infrastructure.Identity;
using AbhiRam.ERP.Infrastructure.Persistence;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class SetupVm
{
    [Required, Display(Name = "Legal name")] public string LegalName { get; set; } = "Abhi Ram Software Solutions Pvt. Ltd.";
    [Required, Display(Name = "Short name")] public string ShortName { get; set; } = "Abhi Ram Software";
    [Display(Name = "CIN")] public string? Cin { get; set; }
    [Display(Name = "PAN")] public string? Pan { get; set; }
    [Display(Name = "GSTIN")] public string? Gstin { get; set; }
    public string? Website { get; set; } = "https://abhiramsoft.com";
    public string? Tagline { get; set; } = "Innovation, Trust, and Experience.";
    [Display(Name = "Registered office address")] public string? Address { get; set; }
    [Required, Display(Name = "City")] public string City { get; set; } = "Hyderabad";
    [Display(Name = "State")] public string? State { get; set; } = "Telangana";
    [Required, Display(Name = "Your full name")] public string FounderName { get; set; } = "";
    [Required, EmailAddress, Display(Name = "Your work email")] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 10)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")] public string Confirm { get; set; } = "";
}

public sealed class SetupFinishVm
{
    public bool CreateProducts { get; set; } = true;
    public bool CreateChartOfAccounts { get; set; } = true;
    [Display(Name = "Second founder's full name")] public string? Founder2Name { get; set; }
    [EmailAddress, Display(Name = "Second founder's email")] public string? Founder2Email { get; set; }
    [Display(Name = "Second founder's role")] public string Founder2Role { get; set; } = "CEO and QA manager";
    [Display(Name = "Your shares")] public long? Founder1Shares { get; set; }
    [Display(Name = "Second founder's shares")] public long? Founder2Shares { get; set; }
    [Display(Name = "Face value per share (₹)")] public decimal FaceValue { get; set; } = 10;
    [Display(Name = "Date of allotment")] public DateOnly? AllotmentDate { get; set; }
    [Display(Name = "Bank name")] public string? BankName { get; set; }
    [Display(Name = "Account number, last 4 digits")] public string? BankLast4 { get; set; }
    [Display(Name = "Balance today (₹)")] public decimal? OpeningBalance { get; set; }
}

/// <summary>One-time setup: the first founder creates the company and their own login, then optionally the product workspaces, accounts, shareholding and bank.</summary>
public sealed class SetupController(ErpDbContext db, UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn,
    HttpCurrentUser current, IClock clock) : ErpController
{
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Index()
    {
        if (await db.Set<Company>().AnyAsync()) return User.Identity?.IsAuthenticated == true ? RedirectToAction(nameof(Finish)) : Redirect("/Account/Login");
        return View(new SetupVm());
    }

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Index(SetupVm vm)
    {
        if (await db.Set<Company>().AnyAsync()) return Redirect("/Account/Login");
        if (!ModelState.IsValid) return View(vm);
        await using var tx = await db.Database.BeginTransactionAsync();
        var company = new Company
        {
            LegalName = vm.LegalName.Trim(), ShortName = vm.ShortName.Trim(), Cin = vm.Cin, Pan = vm.Pan, Gstin = vm.Gstin, Website = vm.Website, Tagline = vm.Tagline,
            RegisteredAddress = vm.Address, CountryCode = "IN", BaseCurrency = "INR", FyStartMonth = 4, TimeZoneId = "Asia/Kolkata",
        };
        db.Add(company);
        await db.SaveChangesAsync();
        current.CompanyOverride = company.Id;
        db.CompanyOverride = company.Id;
        db.Add(new Location { Name = "Registered office", IsRegisteredOffice = true, AddressLine1 = vm.Address ?? vm.City, City = vm.City, State = vm.State, CountryCode = "IN" });
        var numbers = new NumberingService(db, clock, current);
        var founder = new Employee
        {
            EmployeeCode = await numbers.NextAsync("ARS", yearly: false), FirstName = vm.FounderName.Split(' ', 2)[0], LastName = vm.FounderName.Contains(' ') ? vm.FounderName.Split(' ', 2)[1] : null,
            WorkEmail = vm.Email, EmploymentType = EmploymentType.Founder, EmploymentStatus = EmploymentStatus.Active,
        };
        db.Add(founder);
        await db.SaveChangesAsync();
        var user = new ApplicationUser { UserName = vm.Email, Email = vm.Email, FullName = vm.FounderName, CompanyId = company.Id, EmployeeId = founder.Id, EmailConfirmed = true, CreatedAtUtc = clock.UtcNow };
        var r = await users.CreateAsync(user, vm.Password);
        if (!r.Succeeded)
        {
            await tx.RollbackAsync();
            foreach (var e in r.Errors) ModelState.AddModelError("", e.Description);
            return View(vm);
        }
        await users.AddToRoleAsync(user, Roles.Founder);
        founder.UserId = user.Id;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        SetupRedirectMiddleware.Reset();
        await signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction(nameof(Finish));
    }

    [HttpGet]
    public IActionResult Finish()
    {
        Require("Organization.Manage");
        return View(new SetupFinishVm { AllotmentDate = clock.Today });
    }

    [HttpPost]
    public async Task<IActionResult> Finish(SetupFinishVm vm)
    {
        Require("Organization.Manage");
        await using var tx = await db.Database.BeginTransactionAsync();
        var done = new List<string>();
        var me = await db.Set<Employee>().FindAsync(Me.EmployeeId);
        if (vm.CreateProducts && !await db.Set<Product>().AnyAsync())
        {
            foreach (var (code, name, summary, caps) in ProductSeeds)
            {
                var p = new Product { Code = code, Name = name, Summary = summary, Capabilities = caps, Stage = ProductStage.Development, OwnerEmployeeId = me?.Id,
                    PrivacyNotes = code is "CC" or "VC" ? "Healthcare product: never store real patient data in development or demo environments." : null };
                db.Add(p);
                await db.SaveChangesAsync();
                var proj = new Project { Code = code, Name = name, Category = ProjectCategory.Product, ProductId = p.Id, ProjectManagerId = me?.Id, Status = ProjectStatus.Active, Priority = Priority.High, StartDate = clock.Today, Methodology = Methodology.Scrum };
                db.Add(proj);
                await db.SaveChangesAsync();
                if (me is not null) db.Add(new ProjectMember { ProjectId = proj.Id, EmployeeId = me.Id, Role = ProjectRole.Manager });
            }
            await db.SaveChangesAsync();
            done.Add("three product workspaces and their projects (CareConnect, VisionCare, Government AMS)");
        }
        if (vm.CreateChartOfAccounts && !await db.Set<LedgerAccount>().AnyAsync())
        {
            var byCode = new Dictionary<string, LedgerAccount>();
            foreach (var (code, name, type, bank) in AccountSeeds) { var a = new LedgerAccount { Code = code, Name = name, Type = type, IsBankOrCash = bank }; db.Add(a); byCode[code] = a; }
            await db.SaveChangesAsync();
            db.Add(new PostingSettings
            {
                ReceivableAccountId = byCode["1100"].Id, RevenueAccountId = byCode["4000"].Id, TaxPayableAccountId = byCode["2300"].Id, PayableAccountId = byCode["2000"].Id,
                EmployeePayableAccountId = byCode["2100"].Id, PayrollExpenseAccountId = byCode["5000"].Id, DeductionsPayableAccountId = byCode["2200"].Id, FxGainLossAccountId = byCode["4900"].Id,
                ShareCapitalAccountId = byCode["3000"].Id, FounderLoanAccountId = byCode["2400"].Id, DirectorRemunerationAccountId = byCode["5100"].Id, DividendAccountId = byCode["3300"].Id,
            });
            foreach (var (name, code) in new[] { ("Travel", "5500"), ("Software subscriptions", "5200"), ("Cloud and infrastructure", "5300"), ("Office and rent", "5400"), ("Marketing", "5600"), ("Professional fees", "5700"), ("Recruitment", "5900"), ("Training and learning", "5950"), ("Project expenses", "5990"), ("Founder reimbursements", "5990") })
                db.Add(new ExpenseCategory { Name = name, LedgerAccountId = byCode[code].Id });
            await db.SaveChangesAsync();
            done.Add("a starter chart of accounts with posting accounts and expense categories");
        }
        if (!string.IsNullOrWhiteSpace(vm.BankName))
        {
            var ledger = new LedgerAccount { Code = $"10{await db.Set<BankAccount>().CountAsync() + 1:00}", Name = vm.BankName.Trim(), Type = AccountType.Asset, IsBankOrCash = true };
            db.Add(ledger);
            await db.SaveChangesAsync();
            db.Add(new BankAccount { Name = $"{vm.BankName.Trim()} current account", BankName = vm.BankName.Trim(), AccountNumberLast4 = vm.BankLast4, Currency = "INR", CountryCode = "IN", OpeningDate = clock.Today, LedgerAccountId = ledger.Id });
            await db.SaveChangesAsync();
            if (vm.OpeningBalance is > 0)
            {
                var equity = await db.Set<LedgerAccount>().FirstOrDefaultAsync(a => a.Code == "3200");
                if (equity is not null)
                {
                    var posting = HttpContext.RequestServices.GetRequiredService<PostingService>();
                    var je = await posting.PostAsync(clock.Today, "Opening bank balance", JournalSource.Opening, null,
                        [posting.Line(ledger.Id, "INR", "INR", vm.OpeningBalance.Value, 0, 1, clock.Today), posting.Line(equity.Id, "INR", "INR", 0, vm.OpeningBalance.Value, 1, clock.Today)]);
                    await db.SaveChangesAsync();
                }
            }
            done.Add($"bank account {vm.BankName}" + (vm.OpeningBalance is > 0 ? $" with an opening balance of ₹{vm.OpeningBalance:N0}" : ""));
        }
        string? tempPassword = null;
        if (!string.IsNullOrWhiteSpace(vm.Founder2Name) && !string.IsNullOrWhiteSpace(vm.Founder2Email))
        {
            var numbers = HttpContext.RequestServices.GetRequiredService<NumberingService>();
            var f2 = new Employee
            {
                EmployeeCode = await numbers.NextAsync("ARS", yearly: false), FirstName = vm.Founder2Name.Split(' ', 2)[0], LastName = vm.Founder2Name.Contains(' ') ? vm.Founder2Name.Split(' ', 2)[1] : null,
                WorkEmail = vm.Founder2Email, EmploymentType = EmploymentType.Founder, EmploymentStatus = EmploymentStatus.Active, Skills = vm.Founder2Role,
            };
            db.Add(f2);
            await db.SaveChangesAsync();
            tempPassword = UsersController.TempPassword();
            var u2 = new ApplicationUser { UserName = vm.Founder2Email, Email = vm.Founder2Email, FullName = vm.Founder2Name, CompanyId = Me.CompanyId, EmployeeId = f2.Id, EmailConfirmed = true, MustChangePassword = true, CreatedAtUtc = clock.UtcNow };
            var r = await users.CreateAsync(u2, tempPassword);
            if (!r.Succeeded) { Fail(string.Join(" ", r.Errors.Select(e => e.Description))); return View(vm); }
            await users.AddToRoleAsync(u2, Roles.Founder);
            f2.UserId = u2.Id;
            foreach (var proj in await db.Set<Project>().ToListAsync()) db.Add(new ProjectMember { ProjectId = proj.Id, EmployeeId = f2.Id, Role = ProjectRole.TechLead });
            await db.SaveChangesAsync();
            done.Add($"{vm.Founder2Name}'s employee record and Founder login");
            if (vm.Founder1Shares is > 0 || vm.Founder2Shares is > 0)
            {
                var date = vm.AllotmentDate ?? clock.Today;
                foreach (var (emp, shares) in new[] { (me, vm.Founder1Shares), (f2, vm.Founder2Shares) })
                {
                    if (emp is null || shares is not > 0) continue;
                    var holder = new Shareholder { FullName = emp.FullName, EmployeeId = emp.Id, IsDirector = true, Email = emp.WorkEmail };
                    db.Add(holder);
                    await db.SaveChangesAsync();
                    db.Add(new ShareholdingEntry { ShareholderId = holder.Id, EntryDate = date, EntryType = ShareEntryType.Allotment, Shares = shares.Value, FaceValue = vm.FaceValue, PricePerShare = vm.FaceValue, Notes = "Entered at setup from company records" });
                }
                await db.SaveChangesAsync();
                done.Add("the share register (see Governance → Cap table)");
            }
        }
        await tx.CommitAsync();
        TempData["ok"] = done.Count == 0 ? "Setup complete." : "Setup complete: created " + string.Join("; ", done) + ".";
        if (tempPassword is not null) TempData["temp"] = $"Temporary password for {vm.Founder2Email}: {tempPassword} (shown once; they must change it at first sign-in).";
        return Redirect("/");
    }

    private static readonly (string Code, string Name, string Summary, string Caps)[] ProductSeeds =
    [
        ("CC", "CareConnect", "Healthcare integration platform", "HL7 v2, FHIR, XML, JSON, REST APIs, MLLP, SFTP, message transformation, mapping engine, integration channels, routing, message validation, error handling, retry management, audit logging, multi-tenant architecture, integration monitoring"),
        ("VC", "VisionCare", "Eye-care and ophthalmology management platform", "Patient modules, eye examination workflows, retina functionality, imaging, clinical workflows"),
        ("AMS", "Government AMS", "Advertisement Management System for government organizations", "Advertisement workflows, government departments, media management, GIS, field operations, photo and location verification, reporting, analytics, approvals"),
    ];

    private static readonly (string, string, AccountType, bool)[] AccountSeeds =
    [
        ("1010", "Cash in hand", AccountType.Asset, true), ("1100", "Accounts receivable", AccountType.Asset, false), ("1200", "GST input credit", AccountType.Asset, false),
        ("1300", "TDS receivable", AccountType.Asset, false), ("1400", "Prepaid expenses", AccountType.Asset, false), ("1500", "Computers and equipment", AccountType.Asset, false),
        ("2000", "Accounts payable", AccountType.Liability, false), ("2100", "Employee reimbursements payable", AccountType.Liability, false), ("2200", "Statutory deductions payable", AccountType.Liability, false),
        ("2300", "GST output payable", AccountType.Liability, false), ("2400", "Founder loans payable", AccountType.Liability, false), ("2500", "Salaries payable", AccountType.Liability, false),
        ("3000", "Share capital", AccountType.Equity, false), ("3100", "Retained earnings", AccountType.Equity, false), ("3200", "Opening balance equity", AccountType.Equity, false), ("3300", "Dividends paid", AccountType.Equity, false),
        ("4000", "Software services revenue", AccountType.Revenue, false), ("4100", "Product licence and subscription revenue", AccountType.Revenue, false), ("4200", "Other income", AccountType.Revenue, false), ("4900", "Foreign exchange gain or loss", AccountType.Revenue, false),
        ("5000", "Salaries and stipends", AccountType.Expense, false), ("5100", "Director remuneration", AccountType.Expense, false), ("5200", "Software subscriptions", AccountType.Expense, false),
        ("5300", "Cloud and infrastructure", AccountType.Expense, false), ("5400", "Office and rent", AccountType.Expense, false), ("5500", "Travel", AccountType.Expense, false),
        ("5600", "Marketing", AccountType.Expense, false), ("5700", "Professional and compliance fees", AccountType.Expense, false), ("5800", "Bank charges", AccountType.Expense, false),
        ("5900", "Recruitment", AccountType.Expense, false), ("5950", "Training and learning", AccountType.Expense, false), ("5990", "Miscellaneous expenses", AccountType.Expense, false),
    ];
}
