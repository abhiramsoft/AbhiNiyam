using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Platform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.ViewComponents;

public sealed class NotificationsViewComponent(IAppDbContext db, ICurrentUser me) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = me.UserId is null ? [] : await db.Set<Notification>().Where(n => n.UserId == me.UserId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAtUtc).Take(8).ToListAsync();
        var count = me.UserId is null ? 0 : await db.Set<Notification>().CountAsync(n => n.UserId == me.UserId && !n.IsRead);
        return View((items, count));
    }
}
