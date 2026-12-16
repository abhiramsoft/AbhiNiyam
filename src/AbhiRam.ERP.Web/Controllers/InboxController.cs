using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Messaging;
using AbhiRam.ERP.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Web.Controllers;

public sealed class InboxRow
{
    public required Conversation Conversation { get; init; }
    public required ConversationMember Mine { get; init; }
    public required string Name { get; init; }
    public required string Initials { get; init; }
    public int Unread { get; init; }
    public List<string> Others { get; init; } = [];
}

public sealed class InboxVm
{
    public string Filter { get; set; } = "all";
    public string? Query { get; set; }
    public List<InboxRow> Rows { get; set; } = [];
    public Dictionary<string, int> Counts { get; set; } = [];
    public InboxRow? Open { get; set; }
    public List<Message> Messages { get; set; } = [];
    public Dictionary<long, Employee> People { get; set; } = [];
    public List<Employee> Team { get; set; } = [];
    public long MeId { get; set; }
    public int TotalUnread { get; set; }
    public List<InboxRow> Upcoming { get; set; } = [];
}

/// <summary>Team inbox: direct and group messages between people in the company, and meetings with their agenda and follow-up.</summary>
[Route("Inbox")]
public class InboxController(IAppDbContext db, IClock clock, INotifier notifier) : ErpController
{
    private long MeId => Me.EmployeeId ?? throw new ForbiddenException("The inbox needs an employee record linked to your login.");

    [HttpGet("")]
    public async Task<IActionResult> Index(string f = "all", string? q = null, long? c = null)
    {
        if (Me.EmployeeId is null) { Fail("The inbox needs an employee record linked to your login."); return Redirect("/"); }
        var me = MeId;
        var mine = await db.Set<ConversationMember>().Include(m => m.Conversation).ThenInclude(x => x!.Members).ThenInclude(m => m.Employee)
            .Where(m => m.EmployeeId == me).ToListAsync();
        var unread = await db.Set<Message>()
            .Where(x => x.SenderEmployeeId != me && db.Set<ConversationMember>().Any(m => m.ConversationId == x.ConversationId && m.EmployeeId == me && (m.LastReadAtUtc == null || x.SentAtUtc > m.LastReadAtUtc)))
            .GroupBy(x => x.ConversationId).Select(g => new { g.Key, N = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.N);

        var rows = mine.Select(m => Row(m, me, unread.GetValueOrDefault(m.ConversationId))).OrderByDescending(r => r.Conversation.LastMessageAtUtc).ToList();
        var now = clock.UtcNow;
        var vm = new InboxVm
        {
            Filter = f, Query = q, MeId = me,
            Counts = new()
            {
                ["all"] = rows.Count(r => !r.Mine.IsArchived), ["unread"] = rows.Count(r => r.Unread > 0 && !r.Mine.IsArchived),
                ["starred"] = rows.Count(r => r.Mine.IsStarred), ["meetings"] = rows.Count(r => r.Conversation.Kind == ConversationKind.Meeting && !r.Mine.IsArchived),
                ["archived"] = rows.Count(r => r.Mine.IsArchived),
            },
            TotalUnread = rows.Where(r => !r.Mine.IsArchived).Sum(r => r.Unread),
            Upcoming = rows.Where(r => r.Conversation.Kind == ConversationKind.Meeting && r.Conversation.MeetingStartUtc >= now.AddHours(-1)).OrderBy(r => r.Conversation.MeetingStartUtc).Take(4).ToList(),
            Team = await db.Set<Employee>().Where(e => e.Id != me && e.EmploymentStatus != EmploymentStatus.Exited).OrderBy(e => e.FirstName).ToListAsync(),
        };
        IEnumerable<InboxRow> list = f switch
        {
            "unread" => rows.Where(r => r.Unread > 0 && !r.Mine.IsArchived),
            "starred" => rows.Where(r => r.Mine.IsStarred),
            "meetings" => rows.Where(r => r.Conversation.Kind == ConversationKind.Meeting && !r.Mine.IsArchived),
            "archived" => rows.Where(r => r.Mine.IsArchived),
            _ => rows.Where(r => !r.Mine.IsArchived),
        };
        if (!string.IsNullOrWhiteSpace(q))
            list = list.Where(r => r.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || (r.Conversation.LastMessagePreview ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        vm.Rows = list.ToList();

        if (c is { } id && rows.FirstOrDefault(r => r.Conversation.Id == id) is { } open)
        {
            vm.Open = open;
            vm.Messages = await db.Set<Message>().Where(x => x.ConversationId == id).OrderBy(x => x.SentAtUtc).ToListAsync();
            vm.People = open.Conversation.Members.Where(m => m.Employee is not null).ToDictionary(m => m.EmployeeId, m => m.Employee!);
            if (open.Unread > 0)
            {
                open.Mine.LastReadAtUtc = now;
                await db.SaveChangesAsync();
            }
        }
        return View(vm);
    }

    private static InboxRow Row(ConversationMember m, long me, int unread)
    {
        var c = m.Conversation!;
        var others = c.Members.Where(x => x.EmployeeId != me && x.Employee is not null).Select(x => x.Employee!.FullName).ToList();
        var name = !string.IsNullOrWhiteSpace(c.Title) ? c.Title! : others.Count > 0 ? string.Join(", ", others) : "Notes to self";
        return new InboxRow { Conversation = c, Mine = m, Name = name, Initials = Initials(name), Unread = unread, Others = others };
    }

    /// <summary>A Jitsi Meet room needs no account; the random name keeps it unguessable.</summary>
    internal static string NewVideoLink() =>
        "https://meet.jit.si/AbhiNiyam-" + Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();

    public static string Initials(string name)
    {
        var parts = name.Split([' ', ',', '.', '-'], StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 0 ? "?" : string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
    }

    [HttpPost("New"), ValidateAntiForgeryToken]
    public async Task<IActionResult> New(long[] to, string? title, string body, bool meeting = false, DateTime? meetingStart = null, int? meetingMinutes = null, string? meetingLocation = null, string? meetingMode = null)
    {
        if (meeting)
        {
            meetingLocation = meetingLocation?.Trim();
            if (meetingMode == "video" || (meetingMode is null && string.IsNullOrEmpty(meetingLocation)))
                meetingLocation = NewVideoLink();
            else if (meetingMode == "link" && !(Uri.TryCreate(meetingLocation, UriKind.Absolute, out var u) && u.Scheme == "https"))
            { Fail("Paste the full meeting link, starting with https://"); return Redirect("/Inbox"); }
        }
        var me = MeId;
        var people = to.Where(x => x != me).Distinct().ToList();
        if (people.Count == 0) { Fail("Pick at least one person."); return Redirect("/Inbox"); }
        if (string.IsNullOrWhiteSpace(body)) { Fail("Write a message."); return Redirect("/Inbox"); }
        if (await db.Set<Employee>().CountAsync(e => people.Contains(e.Id)) != people.Count) { Fail("Someone you picked is not in the company."); return Redirect("/Inbox"); }
        if (meeting && meetingStart is null) { Fail("Give the meeting a date and time."); return Redirect("/Inbox"); }

        var now = clock.UtcNow;
        // A direct message to one person continues the existing direct conversation.
        Conversation? conv = null;
        if (!meeting && people.Count == 1 && string.IsNullOrWhiteSpace(title))
            conv = await db.Set<Conversation>().Include(x => x.Members)
                .Where(x => x.Kind == ConversationKind.Direct && x.Members.Count == 2 && x.Members.Any(m => m.EmployeeId == me) && x.Members.Any(m => m.EmployeeId == people[0]))
                .FirstOrDefaultAsync();
        if (conv is null)
        {
            conv = new Conversation
            {
                Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim(),
                Kind = meeting ? ConversationKind.Meeting : people.Count == 1 ? ConversationKind.Direct : ConversationKind.Group,
                MeetingStartUtc = meeting && meetingStart is { } ms ? Time.ToUtc(ms) : null,
                MeetingMinutes = meeting ? meetingMinutes ?? 30 : null,
                MeetingLocation = meeting ? meetingLocation : null,
            };
            conv.Members.Add(new ConversationMember { EmployeeId = me, LastReadAtUtc = now });
            foreach (var p in people) conv.Members.Add(new ConversationMember { EmployeeId = p });
            db.Set<Conversation>().Add(conv);
        }
        AddMessage(conv, me, body, now);
        await db.SaveChangesAsync();
        var what = meeting ? $"Meeting invite: {conv.Title ?? "team meeting"}" : "New message in your inbox";
        foreach (var p in people) await notifier.NotifyEmployeeAsync(p, what, $"/Inbox?c={conv.Id}");
        return Redirect($"/Inbox?c={conv.Id}");
    }

    [HttpPost("{id:long}/Send"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(long id, string body)
    {
        var me = MeId;
        var conv = await db.Set<Conversation>().Include(x => x.Members).FirstOrDefaultAsync(x => x.Id == id && x.Members.Any(m => m.EmployeeId == me));
        if (conv is null) return NotFound();
        if (string.IsNullOrWhiteSpace(body)) return Redirect($"/Inbox?c={id}");
        var now = clock.UtcNow;
        AddMessage(conv, me, body, now);
        foreach (var m in conv.Members) { if (m.EmployeeId == me) m.LastReadAtUtc = now; else m.IsArchived = false; }
        await db.SaveChangesAsync();
        foreach (var m in conv.Members.Where(m => m.EmployeeId != me)) await notifier.NotifyEmployeeAsync(m.EmployeeId, "New message in your inbox", $"/Inbox?c={id}");
        return Redirect($"/Inbox?c={id}#end");
    }

    [HttpPost("{id:long}/Toggle"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(long id, string what, string f = "all")
    {
        var me = MeId;
        var m = await db.Set<ConversationMember>().FirstOrDefaultAsync(x => x.ConversationId == id && x.EmployeeId == me);
        if (m is null) return NotFound();
        if (what == "star") m.IsStarred = !m.IsStarred;
        else if (what == "archive") m.IsArchived = !m.IsArchived;
        else if (what == "unread") m.LastReadAtUtc = null;
        await db.SaveChangesAsync();
        return Redirect(what == "star" ? $"/Inbox?f={f}&c={id}" : $"/Inbox?f={f}");
    }

    private static void AddMessage(Conversation conv, long sender, string body, DateTime now)
    {
        body = body.Trim();
        conv.Messages.Add(new Message { SenderEmployeeId = sender, Body = body, SentAtUtc = now });
        conv.LastMessageAtUtc = now;
        conv.LastSenderEmployeeId = sender;
        conv.LastMessagePreview = body.Length > 140 ? body[..140] + "…" : body;
    }
}
