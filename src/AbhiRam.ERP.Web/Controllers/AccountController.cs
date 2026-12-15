using System.ComponentModel.DataAnnotations;
using System.Text;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Infrastructure.Identity;
using AbhiRam.ERP.Infrastructure.Persistence;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class LoginVm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public sealed class TwoFactorVm
{
    [Required, StringLength(7, MinimumLength = 6)] public string Code { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public sealed class ChangePasswordVm
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")] public string Current { get; set; } = "";
    [Required, DataType(DataType.Password), Display(Name = "New password"), StringLength(100, MinimumLength = 10)] public string New { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(New)), Display(Name = "Confirm new password")] public string Confirm { get; set; } = "";
}

public sealed class AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users, ErpDbContext db) : ErpController
{
    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginVm { ReturnUrl = returnUrl });

    [AllowAnonymous, HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = await users.FindByEmailAsync(vm.Email);
        string? failure = null;
        if (user is null) failure = "UnknownUser";
        else if (!user.IsActive) failure = "Deactivated";
        Microsoft.AspNetCore.Identity.SignInResult? result = null;
        if (failure is null)
        {
            result = await signIn.PasswordSignInAsync(user!, vm.Password, vm.RememberMe, lockoutOnFailure: true);
            failure = result.Succeeded ? null : result.IsLockedOut ? "LockedOut" : result.RequiresTwoFactor ? null : "BadPassword";
        }
        db.Set<LoginHistory>().Add(new LoginHistory
        {
            UserId = user?.Id, UserName = vm.Email, AtUtc = DateTime.UtcNow, Succeeded = failure is null && result?.Succeeded == true, FailureReason = failure ?? (result?.RequiresTwoFactor == true ? "MfaRequired" : null),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(), UserAgent = Request.Headers.UserAgent.ToString()[..Math.Min(400, Request.Headers.UserAgent.ToString().Length)],
        });
        await db.SaveChangesAsync();
        if (result?.RequiresTwoFactor == true) return RedirectToAction(nameof(TwoFactor), new { vm.ReturnUrl, vm.RememberMe });
        if (failure is null && result?.Succeeded == true)
        {
            if (user!.MustChangePassword) { Success("Welcome! Please choose your own password before you continue."); return RedirectToAction(nameof(Profile)); }
            return LocalRedirect(Url.IsLocalUrl(vm.ReturnUrl) ? vm.ReturnUrl! : "/");
        }
        ModelState.AddModelError("", failure == "LockedOut" ? "Too many failed attempts. The account is locked for 15 minutes." : failure == "Deactivated" ? "This account has been deactivated." : "Email or password is incorrect.");
        return View(vm);
    }

    [AllowAnonymous, HttpGet]
    public IActionResult TwoFactor(string? returnUrl, bool rememberMe) => View(new TwoFactorVm { ReturnUrl = returnUrl, RememberMe = rememberMe });

    [AllowAnonymous, HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> TwoFactor(TwoFactorVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var result = await signIn.TwoFactorAuthenticatorSignInAsync(vm.Code.Replace(" ", ""), vm.RememberMe, rememberClient: false);
        if (result.Succeeded) return LocalRedirect(Url.IsLocalUrl(vm.ReturnUrl) ? vm.ReturnUrl! : "/");
        ModelState.AddModelError("", result.IsLockedOut ? "The account is locked for 15 minutes." : "That code is not valid.");
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult Denied() => View("~/Views/Shared/Denied.cshtml");

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var u = await users.GetUserAsync(User);
        ViewBag.User = u;
        return View(new ChangePasswordVm());
    }

    [HttpPost]
    public async Task<IActionResult> Profile(ChangePasswordVm vm)
    {
        var u = await users.GetUserAsync(User) ?? throw new InvalidOperationException();
        ViewBag.User = u;
        if (!ModelState.IsValid) return View(vm);
        var r = await users.ChangePasswordAsync(u, vm.Current, vm.New);
        if (!r.Succeeded) { foreach (var e in r.Errors) ModelState.AddModelError("", e.Description); return View(vm); }
        u.MustChangePassword = false;
        await users.UpdateAsync(u);
        await signIn.RefreshSignInAsync(u);
        Success("Password changed.");
        return Redirect("/");
    }

    [HttpGet]
    public async Task<IActionResult> Mfa()
    {
        var u = await users.GetUserAsync(User) ?? throw new InvalidOperationException();
        var key = await users.GetAuthenticatorKeyAsync(u);
        if (string.IsNullOrEmpty(key)) { await users.ResetAuthenticatorKeyAsync(u); key = await users.GetAuthenticatorKeyAsync(u); }
        ViewBag.Enabled = u.TwoFactorEnabled;
        ViewBag.Key = FormatKey(key!);
        ViewBag.Uri = $"otpauth://totp/{Uri.EscapeDataString("AbhiNiyam")}:{Uri.EscapeDataString(u.Email!)}?secret={key}&issuer=AbhiNiyam&digits=6";
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Mfa(string code, bool disable = false)
    {
        var u = await users.GetUserAsync(User) ?? throw new InvalidOperationException();
        if (disable) { await users.SetTwoFactorEnabledAsync(u, false); Success("Two-step sign-in turned off."); return RedirectToAction(nameof(Mfa)); }
        var ok = await users.VerifyTwoFactorTokenAsync(u, users.Options.Tokens.AuthenticatorTokenProvider, (code ?? "").Replace(" ", ""));
        if (!ok) { Fail("That code is not valid. Check the time on your phone and try again."); return RedirectToAction(nameof(Mfa)); }
        await users.SetTwoFactorEnabledAsync(u, true);
        Success("Two-step sign-in is on. You'll be asked for a code from your authenticator app when you sign in.");
        return RedirectToAction(nameof(Mfa));
    }

    private static string FormatKey(string key)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < key.Length; i += 4) sb.Append(key.AsSpan(i, Math.Min(4, key.Length - i))).Append(' ');
        return sb.ToString().ToLowerInvariant().Trim();
    }
}
