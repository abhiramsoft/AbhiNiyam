using System.Security.Cryptography;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Documents;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

/// <summary>Company document library with versions. Confidential documents need Documents.Manage; every download of one is logged.</summary>
public class DocumentsController(IAppDbContext db, IFileStore files, IClock clock) : ErpController
{
    private static readonly Dictionary<string, string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = "application/pdf", [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document", [".doc"] = "application/msword",
        [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        [".png"] = "image/png", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".txt"] = "text/plain", [".csv"] = "text/csv", [".zip"] = "application/zip",
    };
    private const long MaxBytes = 20 * 1024 * 1024;

    public async Task<IActionResult> Index(DocumentCategory? category, string? q)
    {
        Require("Documents.View");
        var conf = Me.Has("Documents.Manage");
        var superseded = db.Set<Document>().Where(d => d.PreviousVersionId != null).Select(d => d.PreviousVersionId);
        var query = db.Set<Document>().Where(d => !superseded.Contains(d.Id) && (!d.IsConfidential || conf));
        if (category is { } c) query = query.Where(d => d.Category == c);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(d => d.Title.Contains(q) || d.FileName.Contains(q));
        ViewBag.Category = category; ViewBag.Q = q; ViewBag.Today = clock.Today;
        ViewBag.Counts = await db.Set<Document>().Where(d => !superseded.Contains(d.Id) && (!d.IsConfidential || conf)).GroupBy(d => d.Category).Select(g => new { g.Key, C = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.C);
        return View(await query.OrderBy(d => d.Category).ThenBy(d => d.Title).ToListAsync());
    }

    [HttpPost, RequestSizeLimit(MaxBytes + 1_000_000)]
    public async Task<IActionResult> Upload(IFormFile? file, string title, DocumentCategory category, bool isConfidential, DateOnly? expiresOn, string? notes, long? previousId)
    {
        Require("Documents.Create");
        try
        {
            if (file is null || file.Length == 0) throw new BusinessRuleException("Choose a file.");
            if (file.Length > MaxBytes) throw new BusinessRuleException("Files can be up to 20 MB.");
            var ext = Path.GetExtension(file.FileName);
            if (!Allowed.TryGetValue(ext, out var contentType)) throw new BusinessRuleException($"{ext} files are not allowed. Use PDF, Word, Excel, PowerPoint, images, text or zip.");
            Document? prev = null;
            if (previousId is { } pid)
            {
                prev = await db.Set<Document>().FindAsync(pid) ?? throw new BusinessRuleException("The earlier version was not found.");
                if (prev.IsConfidential && !Me.Has("Documents.Manage")) throw new ForbiddenException();
                if (await db.Set<Document>().AnyAsync(d => d.PreviousVersionId == pid)) throw new BusinessRuleException("A newer version already exists; upload against the latest one.");
            }
            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var hash = Convert.ToHexString(SHA256.HashData(ms.ToArray()));
            ms.Position = 0;
            var path = await files.SaveAsync(ms, Path.GetFileName(file.FileName));
            var doc = new Document
            {
                Title = string.IsNullOrWhiteSpace(title) ? prev?.Title ?? Path.GetFileNameWithoutExtension(file.FileName) : title.Trim(),
                Category = prev?.Category ?? category, IsConfidential = prev?.IsConfidential ?? (isConfidential && Me.Has("Documents.Manage")), ExpiresOn = expiresOn ?? prev?.ExpiresOn, Notes = notes,
                Version = (prev?.Version ?? 0) + 1, PreviousVersionId = prev?.Id, StoragePath = path, FileName = Path.GetFileName(file.FileName), ContentType = contentType, SizeBytes = file.Length, Sha256 = hash,
                EntityType = prev?.EntityType, EntityId = prev?.EntityId,
            };
            db.Set<Document>().Add(doc);
            await db.SaveChangesAsync();
            Success(prev is null ? $"\"{doc.Title}\" uploaded." : $"Version {doc.Version} of \"{doc.Title}\" uploaded.");
        }
        catch (BusinessRuleException ex) { Fail(ex.Message); }
        catch (ForbiddenException) { Fail("You can't change confidential documents."); }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Download(long id)
    {
        Require("Documents.View");
        var d = await db.Set<Document>().FindAsync(id);
        if (d is null) return NotFound();
        if (d.IsConfidential)
        {
            Require("Documents.Manage");
            db.Set<DataAccessLog>().Add(new DataAccessLog { UserId = Me.UserId ?? "", AtUtc = clock.UtcNow, EntityType = nameof(Document), EntityId = id.ToString(), Fields = "download" });
            await db.SaveChangesAsync();
        }
        return File(await files.OpenAsync(d.StoragePath), d.ContentType, d.FileName);
    }

    public async Task<IActionResult> History(long id)
    {
        Require("Documents.View");
        var chain = new List<Document>();
        var cur = await db.Set<Document>().FindAsync(id);
        // Walk forward to the latest, then back through every earlier version.
        while (cur is not null && await db.Set<Document>().FirstOrDefaultAsync(d => d.PreviousVersionId == cur.Id) is { } next) cur = next;
        while (cur is not null) { chain.Add(cur); cur = cur.PreviousVersionId is { } p ? await db.Set<Document>().FindAsync(p) : null; }
        if (chain.Any(d => d.IsConfidential)) Require("Documents.Manage");
        return View(chain);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(long id)
    {
        Require("Documents.Delete");
        var d = await db.FindOrThrow<Document>(id);
        if (d.IsConfidential) Require("Documents.Manage");
        db.Set<Document>().Remove(d);
        await db.SaveChangesAsync();
        Success("Document moved to the recycle bin (kept in the database for audit).");
        return RedirectToAction(nameof(Index));
    }
}
