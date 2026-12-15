using System.Security.Cryptography;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Security;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Infrastructure.Identity;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed record UserRow(ApplicationUser User, IList<string> Roles, Employee? Employee, DateTime? LastLoginUtc);
public sealed class UsersVm
{
    public List<UserRow> Users { get; set; } = [];
    public List<Employee> EmployeesWithoutLogin { get; set; } = [];
    public List<string> RoleNames { get; set; } = [];
    public string? NewTempPassword { get; set; }
    public string? NewUserEmail { get; set; }
}

[Route("Admin/Users")]
public class UsersController(UserManager<ApplicationUser> users, IAppDbContext db) : ErpController
{
    /// <summary>A random first-login password meeting the password policy. The user must change it on first sign-in.</summary>
    public static string TempPassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ", lower = "abcdefghijkmnpqrstuvwxyz", digits = "23456789", symbols = "!@#$%*?";
        var all = upper + lower + digits;
        var chars = new List<char> { Pick(upper), Pick(lower), Pick(digits), Pick(symbols) };
        while (chars.Count < 14) chars.Add(Pick(all));
        return new string(chars.OrderBy(_ => RandomNumberGenerator.GetInt32(1000)).ToArray());
        static char Pick(string s) => s[RandomNumberGenerator.GetInt32(s.Length)];
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        Require("Admin.View");
        var company = Me.CompanyId;
        var list = await users.Users.Where(u => u.CompanyId == company).OrderBy(u => u.FullName).ToListAsync();
        var emps = await db.Set<Employee>().ToListAsync();
        var last = await db.Set<LoginHistory>().Where(l => l.Succeeded).GroupBy(l => l.UserId).Select(g => new { g.Key, At = g.Max(x => x.AtUtc) }).ToDictionaryAsync(x => x.Key ?? "", x => (DateTime?)x.At);
        var vm = new UsersVm { RoleNames = [.. Roles.All], NewTempPassword = TempData["temp"] as string, NewUserEmail = TempData["tempFor"] as string };
        foreach (var u in list)
            vm.Users.Add(new UserRow(u, await users.GetRolesAsync(u), emps.FirstOrDefault(e => e.Id == u.EmployeeId), last.GetValueOrDefault(u.Id)));
        var linked = list.Where(u => u.EmployeeId != null).Select(u => u.EmployeeId).ToHashSet();
        vm.EmployeesWithoutLogin = emps.Where(e => !linked.Contains(e.Id) && e.IsCurrent).OrderBy(e => e.FirstName).ToList();
        return View("~/Views/Admin/Users.cshtml", vm);
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create(long employeeId, string email, string role)
    {
        Require("Admin.Create");
        var emp = await db.Set<Employee>().FirstOrDefaultAsync(e => e.Id == employeeId);
        if (emp is null) { Fail("Choose an employee."); return RedirectToAction(nameof(Index)); }
        if (!Roles.All.Contains(role)) { Fail("Choose a role."); return RedirectToAction(nameof(Index)); }
        if (string.IsNullOrWhiteSpace(email)) email = emp.WorkEmail ?? "";
        var pwd = TempPassword();
        var u = new ApplicationUser { UserName = email.Trim(), Email = email.Trim(), EmailConfirmed = true, FullName = emp.FullName, CompanyId = Me.CompanyId, EmployeeId = emp.Id, MustChangePassword = true };
        var r = await users.CreateAsync(u, pwd);
        if (!r.Succeeded) { Fail(string.Join(" ", r.Errors.Select(e => e.Description))); return RedirectToAction(nameof(Index)); }
        await users.AddToRoleAsync(u, role);
        if (role is not (Roles.Employee or Roles.Founder or Roles.Director)) await users.AddToRoleAsync(u, Roles.Employee);
        emp.UserId = u.Id;
        await db.SaveChangesAsync();
        TempData["temp"] = pwd; TempData["tempFor"] = u.Email;
        Success($"Login created for {emp.FullName}. Share the one-time password below in person or by phone; they must change it at first sign-in.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Roles")]
    public async Task<IActionResult> SetRoles(string id, string[] roles)
    {
        Require("Admin.Edit");
        var u = await users.FindByIdAsync(id);
        if (u is null || u.CompanyId != Me.CompanyId) return NotFound();
        if (u.Id == Me.UserId && !roles.Contains(Roles.Founder) && (await users.GetRolesAsync(u)).Contains(Roles.Founder))
        { Fail("You cannot remove your own Founder role."); return RedirectToAction(nameof(Index)); }
        var current = await users.GetRolesAsync(u);
        await users.RemoveFromRolesAsync(u, current.Except(roles));
        await users.AddToRolesAsync(u, roles.Where(Roles.All.Contains).Except(current));
        await users.UpdateSecurityStampAsync(u);
        Success($"Roles updated for {u.FullName}. They take effect within a minute.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Active")]
    public async Task<IActionResult> SetActive(string id, bool active)
    {
        Require("Admin.Edit");
        var u = await users.FindByIdAsync(id);
        if (u is null || u.CompanyId != Me.CompanyId) return NotFound();
        if (u.Id == Me.UserId) { Fail("You cannot deactivate your own login."); return RedirectToAction(nameof(Index)); }
        u.IsActive = active;
        u.LockoutEnd = active ? null : DateTimeOffset.MaxValue;
        await users.UpdateAsync(u);
        await users.UpdateSecurityStampAsync(u);
        Success(active ? $"{u.FullName} can sign in again." : $"{u.FullName} can no longer sign in.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Reset")]
    public async Task<IActionResult> Reset(string id)
    {
        Require("Admin.Edit");
        var u = await users.FindByIdAsync(id);
        if (u is null || u.CompanyId != Me.CompanyId) return NotFound();
        var pwd = TempPassword();
        await users.RemovePasswordAsync(u);
        var r = await users.AddPasswordAsync(u, pwd);
        if (!r.Succeeded) { Fail(string.Join(" ", r.Errors.Select(e => e.Description))); return RedirectToAction(nameof(Index)); }
        u.MustChangePassword = true;
        await users.UpdateAsync(u);
        await users.UpdateSecurityStampAsync(u);
        TempData["temp"] = pwd; TempData["tempFor"] = u.Email;
        Success($"Password reset for {u.FullName}.");
        return RedirectToAction(nameof(Index));
    }
}

public sealed class RolesVm
{
    public List<IdentityRole> Roles { get; set; } = [];
    public HashSet<(string RoleId, string Permission)> Grants { get; set; } = [];
    public string? Selected { get; set; }
}

[Route("Admin")]
public class AdminController(RoleManager<IdentityRole> roles, UserManager<ApplicationUser> users, IAppDbContext db) : ErpController
{
    [HttpGet("Roles")]
    public async Task<IActionResult> Roles(string? role)
    {
        Require("Admin.View");
        var all = await roles.Roles.OrderBy(r => r.Name).ToListAsync();
        var sel = all.FirstOrDefault(r => r.Id == role) ?? all.FirstOrDefault();
        var grants = await db.Set<RolePermission>().Where(p => p.RoleId == sel!.Id).ToListAsync();
        return View("~/Views/Admin/Roles.cshtml", new RolesVm { Roles = all, Selected = sel?.Id, Grants = grants.Select(g => (g.RoleId, g.Permission)).ToHashSet() });
    }

    [HttpPost("Roles")]
    public async Task<IActionResult> SaveRole(string roleId, string[] perms)
    {
        Require("Admin.Manage");
        var role = await roles.FindByIdAsync(roleId);
        if (role is null) return NotFound();
        var valid = Permissions.All.ToHashSet();
        var want = perms.Where(valid.Contains).ToHashSet();
        if (role.Name == Application.Security.Roles.Founder && !want.Contains("Admin.Manage")) { Fail("The Founder role must keep Admin.Manage so nobody gets locked out."); return Redirect($"/Admin/Roles?role={roleId}"); }
        var current = await db.Set<RolePermission>().Where(p => p.RoleId == roleId).ToListAsync();
        db.Set<RolePermission>().RemoveRange(current.Where(c => !want.Contains(c.Permission)));
        foreach (var p in want.Except(current.Select(c => c.Permission))) db.Set<RolePermission>().Add(new RolePermission { RoleId = roleId, Permission = p });
        db.Set<AuditLog>().Add(new AuditLog { CompanyId = Me.CompanyId, UserId = Me.UserId, UserName = Me.UserName, AtUtc = DateTime.UtcNow, EntityType = "RolePermission", EntityId = role.Name ?? roleId, Action = "Update", NewValues = string.Join(",", want.OrderBy(x => x)) });
        await db.SaveChangesAsync();
        foreach (var u in await users.GetUsersInRoleAsync(role.Name!)) await users.UpdateSecurityStampAsync(u);
        Success($"Permissions for {role.Name} saved. Signed-in users pick them up within a minute.");
        return Redirect($"/Admin/Roles?role={roleId}");
    }

    [HttpGet("Audit")]
    public async Task<IActionResult> Audit(string? entity, string? user, DateOnly? from, DateOnly? to)
    {
        Require("Admin.View");
        var q = db.Set<AuditLog>().Where(a => a.CompanyId == Me.CompanyId);
        if (!string.IsNullOrWhiteSpace(entity)) q = q.Where(a => a.EntityType.Contains(entity));
        if (!string.IsNullOrWhiteSpace(user)) q = q.Where(a => a.UserName != null && a.UserName.Contains(user));
        if (from is { } f) q = q.Where(a => a.AtUtc >= f.ToDateTime(TimeOnly.MinValue));
        if (to is { } t) q = q.Where(a => a.AtUtc < t.AddDays(1).ToDateTime(TimeOnly.MinValue));
        ViewData["entity"] = entity; ViewData["user"] = user; ViewData["from"] = from; ViewData["to"] = to;
        return View("~/Views/Admin/Audit.cshtml", await q.OrderByDescending(a => a.AtUtc).Take(500).ToListAsync());
    }

    [HttpGet("Logins")]
    public async Task<IActionResult> Logins()
    {
        Require("Admin.View");
        var ids = await users.Users.Where(u => u.CompanyId == Me.CompanyId).Select(u => u.Id).ToListAsync();
        return View("~/Views/Admin/Logins.cshtml", await db.Set<LoginHistory>().Where(l => l.UserId == null || ids.Contains(l.UserId)).OrderByDescending(l => l.AtUtc).Take(500).ToListAsync());
    }

    [HttpGet("Outbox")]
    public async Task<IActionResult> Outbox()
    {
        Require("Admin.View");
        Require("Admin.Manage");
        return View("~/Views/Admin/Outbox.cshtml", await db.Set<EmailOutbox>().OrderByDescending(e => e.CreatedAtUtc).Take(300).ToListAsync());
    }
}
