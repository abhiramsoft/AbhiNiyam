using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace AbhiRam.ERP.Web.Infrastructure;

/// <summary>Base for screens: turns business-rule failures into a friendly message instead of an error page.</summary>
public abstract class ErpController : Controller
{
    protected ICurrentUser Me => HttpContext.RequestServices.GetRequiredService<ICurrentUser>();

    protected void Success(string message) => TempData["ok"] = message;
    protected void Fail(string message) => TempData["error"] = message;

    protected async Task<IActionResult> Try(Func<Task> action, Func<IActionResult> onSuccess, string? successMessage = null, Func<IActionResult>? onFailure = null)
    {
        try
        {
            await action();
            if (successMessage is not null) Success(successMessage);
            return onSuccess();
        }
        catch (BusinessRuleException ex) { Fail(ex.Message); }
        catch (ForbiddenException ex) { Fail(ex.Message); }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException) { Fail("Someone else changed this record while you were editing. Reload and try again."); }
        return onFailure?.Invoke() ?? BackOr(onSuccess());
    }

    protected IActionResult BackOr(IActionResult fallback)
    {
        var referer = Request.Headers.Referer.ToString();
        return !string.IsNullOrEmpty(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var u) && u.Host == Request.Host.Host ? Redirect(u.PathAndQuery) : fallback;
    }

    protected void Require(string permission)
    {
        if (!Me.Has(permission)) throw new ForbiddenException($"You need the '{permission}' permission for this page.");
    }
}
