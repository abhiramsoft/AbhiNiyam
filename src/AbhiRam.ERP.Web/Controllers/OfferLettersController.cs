using System.Globalization;
using System.Net;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class OfferLetterViewVm
{
    public OfferLetter Letter { get; init; } = null!;
    public Company? Company { get; init; }
    public string BodyHtml { get; init; } = "";
}

/// <summary>Documents → Offer letters: editable internship and employment letters with an earnings and deductions breakdown.</summary>
public class OfferLettersController(IAppDbContext db, NumberingService numbers, IClock clock) : ErpController
{
    public async Task<IActionResult> Index()
    {
        Require("Recruitment.View");
        return View(await db.Set<OfferLetter>().Include(l => l.Lines).OrderByDescending(l => l.LetterDate).ThenByDescending(l => l.Id).ToListAsync());
    }

    /// <summary>New letter from a template, optionally pre-filled from an approved offer or an existing employee/internship.</summary>
    public async Task<IActionResult> Create(string template = "intern", long? offerId = null, long? employeeId = null)
    {
        Require("Recruitment.Create");
        var company = await db.Set<Company>().FindAsync(Me.RequireCompany());
        var intern = template != "employee";
        var l = new OfferLetter
        {
            LetterDate = clock.Today, JoiningDate = clock.Today.AddDays(14), EmploymentType = intern ? EmploymentType.Intern : EmploymentType.FullTime,
            Designation = intern ? "Software Development Intern" : "", DurationMonths = intern ? 6 : null, ProbationMonths = intern ? null : 6,
            Body = intern ? OfferLetter.InternTemplate : OfferLetter.EmployeeTemplate, WorkLocation = "Hyderabad, Telangana", Currency = Currency.INR,
            SignatoryName = Me.UserName, SignatoryTitle = "Director",
        };
        var comps = intern ? OfferLetter.InternComponents : OfferLetter.EmployeeComponents;
        l.Lines = comps.Select((c, i) => new OfferLetterLine { Kind = c.Kind, Name = c.Name, SortOrder = i }).ToList();
        if (offerId is { } oid && await db.Set<Offer>().FindAsync(oid) is { } o)
        {
            l.OfferId = o.Id; l.CandidateName = o.CandidateName; l.JoiningDate = o.JoiningDate; l.EmploymentType = o.EmploymentType; l.DurationMonths = o.DurationMonths; l.Currency = o.Currency;
            if (o.DesignationId is { } d) l.Designation = (await db.Set<Designation>().FindAsync(d))?.DisplayName ?? l.Designation;
            if (o.ProjectId is { } p) l.InitialProject = (await db.Set<Project>().FindAsync(p))?.Name;
            if (o.CandidateId is { } cid && await db.Set<Candidate>().FindAsync(cid) is { } cand) l.CandidateEmail = cand.Email;
            l.Lines.First(x => x.Kind == PayLineKind.Earning).MonthlyAmount = o.MonthlyPay;
        }
        if (employeeId is { } eid && await db.Set<Employee>().FindAsync(eid) is { } e)
        {
            l.EmployeeId = e.Id; l.CandidateName = e.FullName; l.CandidateEmail = e.PersonalEmail ?? e.WorkEmail; l.JoiningDate = e.JoiningDate ?? l.JoiningDate;
            if (e.DesignationId is { } d) l.Designation = (await db.Set<Designation>().FindAsync(d))?.DisplayName ?? l.Designation;
            if (e.ReportingManagerId is { } m) l.ReportingTo = (await db.Set<Employee>().FindAsync(m))?.FullName;
            if (await db.Set<Internship>().Where(i => i.EmployeeId == e.Id).OrderByDescending(i => i.StartDate).FirstOrDefaultAsync() is { } ship)
            {
                l.Lines.First(x => x.Kind == PayLineKind.Earning).MonthlyAmount = ship.StipendAmount;
                l.DurationMonths = (ship.PlannedEndDate.Year - ship.StartDate.Year) * 12 + ship.PlannedEndDate.Month - ship.StartDate.Month + (ship.PlannedEndDate.Day >= ship.StartDate.Day ? 0 : -1) + 1;
                if (ship.AllocatedProjectId is { } pid) l.InitialProject = (await db.Set<Project>().FindAsync(pid))?.Name;
                if (ship.MentorEmployeeId is { } mid) l.ReportingTo ??= (await db.Set<Employee>().FindAsync(mid))?.FullName;
            }
        }
        ViewBag.Company = company;
        return View("Edit", l);
    }

    public async Task<IActionResult> Edit(long id)
    {
        Require("Recruitment.Edit");
        var l = await db.Set<OfferLetter>().Include(x => x.Lines).SingleOrDefaultAsync(x => x.Id == id);
        if (l is null) return NotFound();
        l.Lines = l.Lines.OrderBy(x => x.Kind).ThenBy(x => x.SortOrder).ToList();
        ViewBag.Company = await db.Set<Company>().FindAsync(Me.RequireCompany());
        return View(l);
    }

    [HttpPost]
    public async Task<IActionResult> Save(OfferLetter input, string? next)
    {
        Require(input.Id == 0 ? "Recruitment.Create" : "Recruitment.Edit");
        foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Lines") || k == nameof(OfferLetter.Number)).ToList()) ModelState.Remove(key);
        var lines = (input.Lines ?? []).Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToList();
        if (lines.Any(x => x.MonthlyAmount < 0)) ModelState.AddModelError("", "Amounts cannot be negative. Put deductions in the Deductions section instead.");
        if (!lines.Any(x => x.Kind == PayLineKind.Earning)) ModelState.AddModelError("", "Add at least one earning (stipend or salary component).");
        if (!ModelState.IsValid) { ViewBag.Company = await db.Set<Company>().FindAsync(Me.RequireCompany()); input.Lines = lines; return View("Edit", input); }

        OfferLetter l;
        if (input.Id == 0)
        {
            l = input;
            l.Number = await numbers.NextAsync("OL");
            l.Status = OfferLetterStatus.Draft;
            l.Lines = [];
            db.Set<OfferLetter>().Add(l);
        }
        else
        {
            l = await db.Set<OfferLetter>().Include(x => x.Lines).SingleAsync(x => x.Id == input.Id);
            if (l.Status is not (OfferLetterStatus.Draft or OfferLetterStatus.Final)) { Fail("A letter that has been sent can't be edited. Duplicate it to make a revised version."); return RedirectToAction(nameof(View), new { id = l.Id }); }
            l.CandidateName = input.CandidateName; l.CandidateAddress = input.CandidateAddress; l.CandidateEmail = input.CandidateEmail; l.Designation = input.Designation;
            l.EmploymentType = input.EmploymentType; l.LetterDate = input.LetterDate; l.JoiningDate = input.JoiningDate; l.DurationMonths = input.DurationMonths; l.ProbationMonths = input.ProbationMonths;
            l.WorkLocation = input.WorkLocation; l.ReportingTo = input.ReportingTo; l.InitialProject = input.InitialProject; l.Currency = input.Currency; l.Body = input.Body;
            l.SignatoryName = input.SignatoryName; l.SignatoryTitle = input.SignatoryTitle;
            db.Set<OfferLetterLine>().RemoveRange(l.Lines);
            l.Lines = [];
            l.Status = OfferLetterStatus.Draft;
        }
        var order = 0;
        foreach (var x in lines.OrderBy(x => x.Kind)) l.Lines.Add(new OfferLetterLine { Kind = x.Kind, Name = x.Name.Trim(), MonthlyAmount = Math.Round(x.MonthlyAmount, 2), SortOrder = order++ });
        await db.SaveChangesAsync();
        Success($"Letter {l.Number} saved.");
        return next == "view" ? RedirectToAction(nameof(View), new { id = l.Id }) : RedirectToAction(nameof(Edit), new { id = l.Id });
    }

    [HttpGet("/OfferLetters/View/{id:long}")]
    public async Task<IActionResult> View(long id)
    {
        Require("Recruitment.View");
        var l = await db.Set<OfferLetter>().Include(x => x.Lines).SingleOrDefaultAsync(x => x.Id == id);
        if (l is null) return NotFound();
        var company = await db.Set<Company>().FindAsync(Me.RequireCompany());
        return base.View("View", new OfferLetterViewVm { Letter = l, Company = company, BodyHtml = Render(l, company) });
    }

    [HttpPost]
    public async Task<IActionResult> Status(long id, OfferLetterStatus status)
    {
        Require(status == OfferLetterStatus.Final ? "Recruitment.Approve" : "Recruitment.Edit");
        var l = await db.FindOrThrow<OfferLetter>(id);
        var ok = (l.Status, status) switch
        {
            (OfferLetterStatus.Draft, OfferLetterStatus.Final) => true,
            (OfferLetterStatus.Final, OfferLetterStatus.Draft) => true,
            (OfferLetterStatus.Final, OfferLetterStatus.Sent) => true,
            (OfferLetterStatus.Sent, OfferLetterStatus.Accepted or OfferLetterStatus.Declined) => true,
            _ => false,
        };
        if (!ok) { Fail($"A {l.Status} letter can't be marked {status}."); return RedirectToAction(nameof(View), new { id }); }
        if (status == OfferLetterStatus.Final) MakerChecker.EnsureDifferent(l.ModifiedBy ?? l.CreatedBy, Me.UserId);
        l.Status = status;
        await db.SaveChangesAsync();
        Success($"Letter marked {status}.");
        return RedirectToAction(nameof(View), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Duplicate(long id)
    {
        Require("Recruitment.Create");
        var s = await db.Set<OfferLetter>().Include(x => x.Lines).SingleAsync(x => x.Id == id);
        var c = new OfferLetter
        {
            Number = await numbers.NextAsync("OL"), OfferId = s.OfferId, EmployeeId = s.EmployeeId, CandidateName = s.CandidateName, CandidateAddress = s.CandidateAddress, CandidateEmail = s.CandidateEmail,
            Designation = s.Designation, EmploymentType = s.EmploymentType, LetterDate = clock.Today, JoiningDate = s.JoiningDate, DurationMonths = s.DurationMonths, ProbationMonths = s.ProbationMonths,
            WorkLocation = s.WorkLocation, ReportingTo = s.ReportingTo, InitialProject = s.InitialProject, Currency = s.Currency, Body = s.Body, SignatoryName = s.SignatoryName, SignatoryTitle = s.SignatoryTitle,
            Lines = s.Lines.Select(x => new OfferLetterLine { Kind = x.Kind, Name = x.Name, MonthlyAmount = x.MonthlyAmount, SortOrder = x.SortOrder }).ToList(),
        };
        db.Set<OfferLetter>().Add(c);
        await db.SaveChangesAsync();
        Success($"Copied to {c.Number}. Edit it and save.");
        return RedirectToAction(nameof(Edit), new { id = c.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(long id)
    {
        Require("Recruitment.Delete");
        var l = await db.FindOrThrow<OfferLetter>(id);
        if (l.Status != OfferLetterStatus.Draft) { Fail("Only draft letters can be deleted."); return RedirectToAction(nameof(View), new { id }); }
        db.Set<OfferLetter>().Remove(l);
        await db.SaveChangesAsync();
        Success("Draft deleted.");
        return RedirectToAction(nameof(Index));
    }

    public static string Money(decimal v, string currency) => (currency == Currency.USD ? "USD " : "₹") + v.ToString("N2", new CultureInfo("en-IN"));

    /// <summary>Fills {{placeholders}} (HTML-encoded) and turns blank-line separated text into paragraphs.</summary>
    public static string Render(OfferLetter l, Company? c)
    {
        var values = new Dictionary<string, string?>
        {
            ["CandidateName"] = l.CandidateName, ["CompanyName"] = c?.LegalName, ["Designation"] = l.Designation, ["JoiningDate"] = l.JoiningDate.ToString("d MMMM yyyy"),
            ["LetterDate"] = l.LetterDate.ToString("d MMMM yyyy"), ["DurationMonths"] = l.DurationMonths?.ToString(), ["ProbationMonths"] = l.ProbationMonths?.ToString(),
            ["InitialProject"] = l.InitialProject, ["ReportingTo"] = l.ReportingTo, ["WorkLocation"] = l.WorkLocation,
            ["MonthlyEarnings"] = Money(l.MonthlyEarnings, l.Currency), ["MonthlyDeductions"] = Money(l.MonthlyDeductions, l.Currency),
            ["NetMonthly"] = Money(l.NetMonthly, l.Currency), ["AnnualCtc"] = Money(l.AnnualCtc, l.Currency),
        };
        var text = WebUtility.HtmlEncode(l.Body.Replace("\r\n", "\n"));
        foreach (var (k, v) in values) text = text.Replace("{{" + k + "}}", string.IsNullOrWhiteSpace(v) ? $"<mark>[{k}]</mark>" : $"<strong>{WebUtility.HtmlEncode(v)}</strong>");
        return string.Join("", text.Split("\n\n", StringSplitOptions.RemoveEmptyEntries).Select(p => $"<p>{p.Trim().Replace("\n", "<br/>")}</p>"));
    }
}
