using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class LetterVm
{
    public string Template { get; set; } = "blank";
    public Company? Company { get; set; }
    public Employee? Employee { get; set; }
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public Internship? Internship { get; set; }
    public string? InternProject { get; set; }
    public List<Employee> People { get; set; } = [];
    public DateOnly Today { get; set; }
    public string SignatoryName { get; set; } = "";

    public static readonly (string Key, string Title, string Icon)[] Templates =
    [
        ("internship-certificate", "Internship completion certificate", "award"),
        ("experience", "Experience letter", "briefcase"),
        ("relieving", "Relieving letter", "door-open"),
        ("employment-verification", "Employment verification (to whom it may concern)", "patch-check"),
        ("blank", "Blank letter on letterhead", "file-earmark"),
    ];
}

/// <summary>Company letters printed on the letterhead. Filled from the employee record, editable on the page, then printed or saved as PDF. Nothing is stored.</summary>
[Route("Letters")]
public class LettersController(IAppDbContext db, IClock clock) : ErpController
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string template = "blank", long? employeeId = null)
    {
        Require("HR.View");
        if (!LetterVm.Templates.Any(t => t.Key == template)) template = "blank";
        var vm = new LetterVm
        {
            Template = template, Today = clock.Today,
            Company = await db.Set<Company>().OrderBy(c => c.Id).FirstOrDefaultAsync(),
            People = await db.Set<Employee>().OrderBy(e => e.FirstName).ToListAsync(),
            SignatoryName = User.FindFirst("full_name")?.Value ?? "",
        };
        if (employeeId is { } id && vm.People.FirstOrDefault(e => e.Id == id) is { } e)
        {
            vm.Employee = e;
            vm.Designation = e.DesignationId is { } d ? await db.Set<Designation>().Where(x => x.Id == d).Select(x => x.Name).FirstOrDefaultAsync() : null;
            vm.Department = e.DepartmentId is { } dp ? await db.Set<Department>().Where(x => x.Id == dp).Select(x => x.Name).FirstOrDefaultAsync() : null;
            vm.Internship = await db.Set<Internship>().Where(i => i.EmployeeId == id).OrderByDescending(i => i.StartDate).FirstOrDefaultAsync();
            if (vm.Internship?.AllocatedProjectId is { } pid) vm.InternProject = await db.Set<Project>().Where(p => p.Id == pid).Select(p => p.Name).FirstOrDefaultAsync();
        }
        return View(vm);
    }
}
