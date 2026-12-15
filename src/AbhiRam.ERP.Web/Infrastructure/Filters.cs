using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Organization;
using AbhiRam.ERP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Infrastructure;

/// <summary>Business-rule and permission failures become a message (pages) or JSON (AJAX), never a stack trace.</summary>
public sealed class BusinessExceptionFilter(ITempDataDictionaryFactory tempData) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (status, message) = context.Exception switch
        {
            ForbiddenException f => (403, f.Message),
            BusinessRuleException b => (400, b.Message),
            _ => (0, ""),
        };
        if (status == 0) return;
        var req = context.HttpContext.Request;
        if (req.Headers.XRequestedWith == "XMLHttpRequest" || req.Headers.Accept.ToString().Contains("application/json") || req.Headers.ContainsKey("RequestVerificationToken"))
        {
            context.Result = new JsonResult(new { ok = false, error = message }) { StatusCode = status };
        }
        else if (status == 403 && req.Method == "GET")
        {
            context.Result = new ViewResult { ViewName = "~/Views/Shared/Denied.cshtml", StatusCode = 403, ViewData = new ViewDataDictionary(new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(), context.ModelState) { ["Message"] = message } };
        }
        else
        {
            tempData.GetTempData(context.HttpContext)["error"] = message;
            var referer = req.Headers.Referer.ToString();
            context.Result = new RedirectResult(string.IsNullOrEmpty(referer) ? "/" : referer);
        }
        context.ExceptionHandled = true;
    }
}

/// <summary>Until a company exists, every signed-out request goes to the one-time setup wizard.</summary>
public sealed class SetupRedirectMiddleware(RequestDelegate next)
{
    private static bool _setupDone;

    public async Task InvokeAsync(HttpContext ctx, ErpDbContext db)
    {
        var path = ctx.Request.Path.Value ?? "";
        if (!_setupDone && !path.StartsWith("/Setup", StringComparison.OrdinalIgnoreCase) && !path.StartsWith("/health") && !Path.HasExtension(path))
        {
            _setupDone = await db.Set<Company>().AnyAsync();
            if (!_setupDone) { ctx.Response.Redirect("/Setup"); return; }
        }
        await next(ctx);
    }

    public static void Reset() => _setupDone = false;
}
