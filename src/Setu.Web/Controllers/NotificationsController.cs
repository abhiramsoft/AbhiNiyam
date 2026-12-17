using Setu.Application.Abstractions;
using Setu.Domain.Platform;
using Setu.Web.Infrastructure;
using Setu.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Setu.Domain.HR;
using Setu.Domain.Projects;
using Setu.Domain.Finance;
using Setu.Domain.Crm;
using Setu.Domain.Documents;
using Setu.Application.Services;

namespace Setu.Web.Controllers;

public class NotificationsController(IAppDbContext db) : ErpController
{
    public async Task<IActionResult> Index() =>
        View(await db.Set<Notification>().Where(n => n.UserId == Me.UserId).OrderByDescending(n => n.CreatedAtUtc).Take(200).ToListAsync());

    public async Task<IActionResult> Open(long id)
    {
        var n = await db.Set<Notification>().FirstOrDefaultAsync(x => x.Id == id && x.UserId == Me.UserId);
        if (n is null) return NotFound();
        n.IsRead = true;
        await db.SaveChangesAsync();
        return LocalRedirect(string.IsNullOrEmpty(n.Url) || !Url.IsLocalUrl(n.Url) ? "/Notifications" : n.Url);
    }

    [HttpPost]
    public async Task<IActionResult> ReadAll()
    {
        await db.Set<Notification>().Where(n => n.UserId == Me.UserId && !n.IsRead).ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>Global search across the records the user may open.</summary>
public class SearchController(IAppDbContext db, ProjectService projects) : ErpController
{
    public async Task<IActionResult> Index(string? q)
    {
        var hits = new List<SearchHit>();
        q = q?.Trim();
        if (!string.IsNullOrEmpty(q) && q.Length >= 2)
        {
            if (Me.Has("HR.View"))
                hits.AddRange((await db.Set<Employee>().Where(e => e.FirstName.Contains(q) || (e.LastName != null && e.LastName.Contains(q)) || e.EmployeeCode.Contains(q) || (e.WorkEmail != null && e.WorkEmail.Contains(q))).Take(10).ToListAsync())
                    .Select(e => new SearchHit("Person", "person", e.DisplayName, e.EmploymentType.ToString(), $"/Employees/{e.Id}")));
            hits.AddRange((await projects.Visible().Where(p => p.Name.Contains(q) || p.Code.Contains(q)).Take(10).ToListAsync())
                .Select(p => new SearchHit("Project", "kanban", p.DisplayName, p.Status.ToString(), $"/Projects/Details/{p.Id}")));
            hits.AddRange((await projects.VisibleItems().Where(w => w.Title.Contains(q) || w.Key.Contains(q)).Take(20).ToListAsync())
                .Select(w => new SearchHit("Task", "check2-square", w.DisplayName, w.Status.ToString(), $"/WorkItems/Details/{w.Id}")));
            if (Me.Has("Finance.View"))
                hits.AddRange((await db.Set<Invoice>().Where(i => i.Number.Contains(q)).Take(10).ToListAsync())
                    .Select(i => new SearchHit("Invoice", "receipt", i.Number, $"{i.Total:N2} {i.Currency}", $"/Workflow/Invoice/{i.Id}")));
            if (Me.Has("CRM.View"))
            {
                hits.AddRange((await db.Set<Customer>().Where(c => c.Name.Contains(q)).Take(10).ToListAsync()).Select(c => new SearchHit("Customer", "building", c.Name, c.Region.ToString(), $"/m/Customer/Edit/{c.Id}")));
                hits.AddRange((await db.Set<Lead>().Where(c => c.CompanyName.Contains(q)).Take(10).ToListAsync()).Select(c => new SearchHit("Lead", "funnel", c.CompanyName, c.Status.ToString(), $"/m/Lead/Edit/{c.Id}")));
            }
            var conf = Me.Has("Documents.Manage");
            if (Me.Has("Documents.View"))
                hits.AddRange((await db.Set<Document>().Where(d => d.Title.Contains(q) || d.FileName.Contains(q)).Where(d => !d.IsConfidential || conf).Take(10).ToListAsync())
                    .Select(d => new SearchHit("Document", "file-earmark", d.Title, d.Category.ToString(), $"/Documents/Download/{d.Id}")));
        }
        ViewData["q"] = q;
        return View(hits);
    }
}
