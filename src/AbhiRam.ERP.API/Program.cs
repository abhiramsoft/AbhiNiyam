using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Infrastructure;
using AbhiRam.ERP.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// AbhiNiyam REST API: the same rules and permissions as the web app, for integrations and a future mobile app.
// Sign in with POST /api/auth/login to get a bearer token, then call the endpoints with "Authorization: Bearer <token>".
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddErpInfrastructure(builder.Configuration);
builder.Services.AddAuthentication(IdentityConstants.BearerScheme).AddBearerToken(IdentityConstants.BearerScheme);
builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder(IdentityConstants.BearerScheme).RequireAuthenticatedUser().Build());
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseExceptionHandler(e => e.Run(async ctx =>
{
    var ex = ctx.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    (ctx.Response.StatusCode, var msg) = ex switch { BusinessRuleException b => (400, b.Message), ForbiddenException f => (403, f.Message), _ => (500, "Unexpected error.") };
    await ctx.Response.WriteAsJsonAsync(new { error = msg });
}));
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health").AllowAnonymous();

app.MapPost("/api/auth/login", async (LoginRequest req, SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users) =>
{
    var u = await users.FindByEmailAsync(req.Email);
    if (u is null || !u.IsActive || u.MustChangePassword) return Results.Unauthorized();
    signIn.AuthenticationScheme = IdentityConstants.BearerScheme;
    var r = await signIn.PasswordSignInAsync(u, req.Password, false, lockoutOnFailure: true);
    return r.Succeeded ? Results.Empty : Results.Unauthorized();
}).AllowAnonymous();

var api = app.MapGroup("/api");
api.MapGet("/me/tasks", async (IAppDbContext db, ICurrentUser me) =>
    await db.Set<WorkItem>().Where(w => w.AssigneeId == me.EmployeeId && w.Status != WorkItemStatus.Completed && w.Status != WorkItemStatus.Cancelled)
        .OrderBy(w => w.DueDate).Select(w => new { w.Id, w.Key, w.Title, w.Status, w.Priority, w.StartDate, w.DueDate, w.EstimatedHours, w.ActualHours }).ToListAsync());
api.MapGet("/projects", async (ProjectService projects) =>
    await projects.Visible().Select(p => new { p.Id, p.Code, p.Name, p.Status, p.StartDate, p.ExpectedEndDate }).ToListAsync());
api.MapPost("/timesheets/entries", async (TimeEntryRequest r, TimesheetService ts) =>
{
    await ts.AddEntryAsync(r.Date, r.ProjectId, r.WorkItemId, r.Hours, r.Billable, r.Notes);
    return Results.Created();
});
api.MapPost("/tasks/{id:long}/status", async (long id, WorkItemStatus to, ProjectService projects) => { await projects.MoveAsync(id, to); return Results.NoContent(); });

app.Run();

public sealed record LoginRequest(string Email, string Password);
public sealed record TimeEntryRequest(DateOnly Date, long ProjectId, long? WorkItemId, decimal Hours, bool Billable, string? Notes);
public partial class Program;
