using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.ViewComponents;

/// <summary>Sidebar link to the team inbox with the number of unread messages.</summary>
public sealed class InboxLinkViewComponent(IAppDbContext db, ICurrentUser me) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(bool active)
    {
        var unread = 0;
        if (me.EmployeeId is { } e)
            unread = await db.Set<Message>().CountAsync(x => x.SenderEmployeeId != e &&
                db.Set<ConversationMember>().Any(m => m.ConversationId == x.ConversationId && m.EmployeeId == e && !m.IsArchived && (m.LastReadAtUtc == null || x.SentAtUtc > m.LastReadAtUtc)));
        return View((active, unread));
    }
}
