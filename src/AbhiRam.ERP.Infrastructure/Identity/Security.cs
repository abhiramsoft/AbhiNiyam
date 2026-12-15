using System.Security.Claims;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AbhiRam.ERP.Infrastructure.Identity;

/// <summary>Reads the signed-in user from the request. Permissions travel as claims, refreshed by the security-stamp check.</summary>
public sealed class HttpCurrentUser(IHttpContextAccessor http) : ICurrentUser
{
    private ClaimsPrincipal? P => http.HttpContext?.User;
    public long? CompanyOverride { get; set; }
    public bool IsAuthenticated => P?.Identity?.IsAuthenticated == true;
    public string? UserId => IsAuthenticated ? P!.FindFirstValue(ClaimTypes.NameIdentifier) : null;
    public string UserName => IsAuthenticated ? P!.FindFirstValue(ErpClaims.FullName) ?? P!.Identity!.Name ?? "" : "system";
    public long? CompanyId => CompanyOverride ?? (long.TryParse(P?.FindFirstValue(ErpClaims.CompanyId), out var c) ? c : null);
    public long? EmployeeId => long.TryParse(P?.FindFirstValue(ErpClaims.EmployeeId), out var e) ? e : null;
    public bool Has(string permission) => P?.HasClaim(ErpClaims.Permission, permission) == true;
}

/// <summary>Used by background jobs: acts for one company with no permissions.</summary>
public sealed class SystemUser(long? companyId) : ICurrentUser
{
    public bool IsAuthenticated => false;
    public string? UserId => null;
    public string UserName => "system";
    public long? CompanyId => companyId;
    public long? EmployeeId => null;
    public bool Has(string permission) => false;
}

public sealed class CompanyClock(TimeProvider time) : IClock
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
    public DateTime UtcNow => time.GetUtcNow().UtcDateTime;
    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(UtcNow, Zone));
    public static DateTime ToLocal(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);
}

public sealed class ErpClaimsFactory(UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles, IOptions<IdentityOptions> options, ErpDbContext db)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(users, roles, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var id = await base.GenerateClaimsAsync(user);
        id.AddClaim(new Claim(ErpClaims.FullName, user.FullName));
        if (user.CompanyId is { } c) id.AddClaim(new Claim(ErpClaims.CompanyId, c.ToString()));
        if (user.EmployeeId is { } e) id.AddClaim(new Claim(ErpClaims.EmployeeId, e.ToString()));
        var roleIds = await db.UserRoles.Where(r => r.UserId == user.Id).Select(r => r.RoleId).ToListAsync();
        var perms = await db.Set<RolePermission>().Where(p => roleIds.Contains(p.RoleId)).Select(p => p.Permission).Distinct().ToListAsync();
        foreach (var p in perms) id.AddClaim(new Claim(ErpClaims.Permission, p));
        return id;
    }
}

public sealed class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}

public sealed class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.HasClaim(ErpClaims.Permission, requirement.Permission)) context.Succeed(requirement);
        return Task.CompletedTask;
    }
}

/// <summary>Turns policy names "perm:Module.Action" into permission requirements, so every permission needs no registration.</summary>
public sealed class PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : DefaultAuthorizationPolicyProvider(options)
{
    public const string Prefix = "perm:";
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        => policyName.StartsWith(Prefix, StringComparison.Ordinal)
            ? new AuthorizationPolicyBuilder().RequireAuthenticatedUser().AddRequirements(new PermissionRequirement(policyName[Prefix.Length..])).Build()
            : await base.GetPolicyAsync(policyName);
}

/// <summary>[HasPermission("HR.View")] on a controller or action: checked on the server for every request.</summary>
public sealed class HasPermissionAttribute(string permission) : AuthorizeAttribute(PermissionPolicyProvider.Prefix + permission);
