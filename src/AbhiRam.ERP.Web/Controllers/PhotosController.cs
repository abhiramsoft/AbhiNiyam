using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace AbhiRam.ERP.Web.Controllers;

/// <summary>Profile photos. Anyone signed in can see colleagues' photos; a person changes their own, HR can change anyone's.</summary>
public class PhotosController(IAppDbContext db, IFileStore files) : ErpController
{
    private const long MaxBytes = 2 * 1024 * 1024;

    [HttpGet("/Employees/{id:long}/Photo")]
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Get(long id)
    {
        var e = await db.Set<Employee>().FindAsync(id);
        if (e?.PhotoPath is null || e.PhotoContentType is null) return NotFound();
        return File(await files.OpenAsync(e.PhotoPath), e.PhotoContentType);
    }

    [HttpPost("/Employees/{id:long}/Photo"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(long id, IFormFile? photo, string? returnUrl)
    {
        if (id != Me.EmployeeId) Require("HR.Edit");
        try
        {
            if (photo is null || photo.Length == 0) throw new BusinessRuleException("Choose a photo.");
            if (photo.Length > MaxBytes) throw new BusinessRuleException("Photos can be up to 2 MB.");
            await using var ms = new MemoryStream();
            await photo.CopyToAsync(ms);
            var type = Sniff(ms.ToArray()) ?? throw new BusinessRuleException("Use a JPG, PNG or WebP image.");
            ms.Position = 0;
            var e = await db.FindOrThrow<Employee>(id);
            e.PhotoPath = await files.SaveAsync(ms, $"photo-{id}{(type == "image/png" ? ".png" : type == "image/webp" ? ".webp" : ".jpg")}");
            e.PhotoContentType = type;
            e.PhotoVersion++;
            await db.SaveChangesAsync();
            Success("Photo updated.");
        }
        catch (BusinessRuleException ex) { Fail(ex.Message); }
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : $"/Employees/{id}");
    }

    [HttpPost("/Employees/{id:long}/Photo/Remove"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(long id, string? returnUrl)
    {
        if (id != Me.EmployeeId) Require("HR.Edit");
        var e = await db.FindOrThrow<Employee>(id);
        e.PhotoPath = null; e.PhotoContentType = null; e.PhotoVersion++;
        await db.SaveChangesAsync();
        Success("Photo removed.");
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : $"/Employees/{id}");
    }

    /// <summary>Content type from the file's first bytes, so a renamed file can't pass as an image.</summary>
    internal static string? Sniff(byte[] b) =>
        b.Length > 12 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF ? "image/jpeg" :
        b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47 ? "image/png" :
        b.Length > 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P' ? "image/webp" : null;
}
