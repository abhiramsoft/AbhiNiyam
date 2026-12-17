using Setu.Application.Abstractions;
using Setu.Domain.HR;
using Setu.Web.Infrastructure;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;

namespace Setu.Web.ViewComponents;

/// <summary>The signed-in person's avatar: their photo if they uploaded one, otherwise initials.</summary>
public sealed class MyAvatarViewComponent(IAppDbContext db, ICurrentUser me) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(string name, string size = "")
    {
        var e = me.EmployeeId is { } id ? await db.Set<Employee>().FindAsync(id) : null;
        return new HtmlContentViewComponentResult(e is null ? Ui.Avatar(name, size) : Ui.Avatar(e, size));
    }
}
