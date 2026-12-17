using Microsoft.AspNetCore.Html;

namespace AbhiRam.ERP.Web.Infrastructure;

public static class UiHelpers
{
    /// <summary>Colour for a status value, by meaning rather than by enum.</summary>
    public static string PillClass(object? v) => v?.ToString() switch
    {
        "Active" or "Approved" or "Posted" or "Paid" or "Completed" or "Won" or "Passed" or "Done" or "Released" or "Achieved" or "Accepted" or "Present" or "Resolved" or "Running" or "Published" or "GA" or "Joined" or "Selected" or "Green" => "pill-green",
        "Submitted" or "PendingApproval" or "InProgress" or "Onboarding" or "Probation" or "Planned" or "Assigned" or "CodeReview" or "QA" or "Sent" or "Open" or "Mitigating" or "Scheduled" or "Interview" or "Development" or "InDevelopment" or "Amber" => "pill-blue",
        "Rejected" or "Lost" or "Cancelled" or "Exited" or "Critical" or "Missed" or "Overdue" or "Terminated" or "Declined" or "Absent" or "Red" or "Escalated" => "pill-red",
        "OnHold" or "High" or "AtRisk" or "Notice" or "Reopened" or "Negotiation" or "Proposal" or "Offered" or "WaitingCustomer" => "pill-orange",
        "Founder" or "Intern" => "pill-purple",
        _ => "",
    };
}

public static class Time
{
    /// <summary>A UTC timestamp shown in the company's time zone.</summary>
    public static DateTime Local(DateTime utc) => AbhiRam.ERP.Infrastructure.Identity.CompanyClock.ToLocal(utc);
    /// <summary>A time typed in the company's time zone, stored as UTC.</summary>
    public static DateTime ToUtc(DateTime local) => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), AbhiRam.ERP.Infrastructure.Identity.CompanyClock.Zone);
    /// <summary>"4 min", "2 h", "3 d" style age for lists.</summary>
    public static string Ago(DateTime utc, DateTime nowUtc)
    {
        var d = nowUtc - utc;
        if (d.TotalMinutes < 1) return "now";
        if (d.TotalMinutes < 60) return $"{(int)d.TotalMinutes} min";
        if (d.TotalHours < 24) return $"{(int)d.TotalHours} h";
        if (d.TotalDays < 7) return $"{(int)d.TotalDays} d";
        return Local(utc).ToString("dd MMM");
    }
}

/// <summary>Small visual building blocks (avatars, rings, sparklines, empty-state art) shared by every page.</summary>
public static class Ui
{
    private static string Enc(string? s) => System.Net.WebUtility.HtmlEncode(s ?? "");
    private static string F(double d) => d.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    public static string Initials(string? name)
    {
        var parts = (name ?? "").Split([' ', ',', '.', '-', '_', '@'], StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 0 ? "?" : string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
    }

    /// <summary>Stable colour index for a name so the same person always gets the same avatar colour.</summary>
    public static int Tone(string? name)
    {
        unchecked { var h = 17; foreach (var c in name ?? "") h = h * 31 + c; return Math.Abs(h % 6); }
    }

    public static IHtmlContent Avatar(string? name, string size = "") =>
        new HtmlString($"<span class=\"avt avt-{Tone(name)} {size}\" title=\"{Enc(name)}\">{Enc(Initials(name))}</span>");

    /// <summary>The person's photo when they have one, otherwise their initials.</summary>
    public static IHtmlContent Avatar(AbhiRam.ERP.Domain.HR.Employee? e, string size = "") =>
        e is null ? HtmlString.Empty : e.PhotoPath is null ? Avatar(e.FullName, size) :
        new HtmlString($"<span class=\"avt photo {size}\" title=\"{Enc(e.FullName)}\" style=\"background-image:url('/Employees/{e.Id}/Photo?v={e.PhotoVersion}')\">{Enc(Initials(e.FullName))}</span>");

    public static IHtmlContent Person(AbhiRam.ERP.Domain.HR.Employee? e, string? sub = null) =>
        e is null ? HtmlString.Empty :
        new HtmlString($"<span class=\"person\">{Avatar(e, "sm")}<span><span class=\"nm\">{Enc(e.FullName)}</span>{(sub is null ? "" : $"<small>{Enc(sub)}</small>")}</span></span>");

    public static IHtmlContent Stack(IEnumerable<AbhiRam.ERP.Domain.HR.Employee> people, int max = 4)
    {
        var list = people.DistinctBy(p => p.Id).ToList();
        var sb = new System.Text.StringBuilder("<span class=\"avt-stack\">");
        foreach (var p in list.Take(max)) sb.Append(Avatar(p, "sm"));
        if (list.Count > max) sb.Append($"<span class=\"avt avt-more sm\">+{list.Count - max}</span>");
        return new HtmlString(sb.Append("</span>").ToString());
    }

    /// <summary>An avatar followed by the name: for table cells and cards.</summary>
    public static IHtmlContent Person(string? name, string? sub = null) =>
        string.IsNullOrWhiteSpace(name) ? HtmlString.Empty :
        new HtmlString($"<span class=\"person\">{Avatar(name, "sm")}<span><span class=\"nm\">{Enc(name)}</span>{(sub is null ? "" : $"<small>{Enc(sub)}</small>")}</span></span>");

    public static IHtmlContent Stack(IEnumerable<string> names, int max = 4)
    {
        var list = names.Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().ToList();
        var sb = new System.Text.StringBuilder("<span class=\"avt-stack\">");
        foreach (var n in list.Take(max)) sb.Append(Avatar(n, "sm"));
        if (list.Count > max) sb.Append($"<span class=\"avt avt-more sm\">+{list.Count - max}</span>");
        return new HtmlString(sb.Append("</span>").ToString());
    }

    /// <summary>Circular progress ring (SVG). Tone: brand, accent, green, red.</summary>
    public static IHtmlContent Ring(double percent, string? center = null, int size = 64, string tone = "brand", string? label = null)
    {
        var p = Math.Clamp(percent, 0, 100);
        const double r = 15.9155; // circumference 100
        var c = center ?? $"{Math.Round(p)}%";
        return new HtmlString($"<span class=\"ring ring-{tone}\" style=\"--s:{size}px\" role=\"img\" aria-label=\"{Enc(label ?? c)}\">" +
            $"<svg viewBox=\"0 0 36 36\"><circle class=\"trk\" cx=\"18\" cy=\"18\" r=\"{F(r)}\"/>" +
            $"<circle class=\"val\" cx=\"18\" cy=\"18\" r=\"{F(r)}\" stroke-dasharray=\"{F(p)} 100\" pathLength=\"100\"/></svg>" +
            $"<b>{Enc(c)}</b></span>");
    }

    /// <summary>Tiny area sparkline for stat tiles. Values in time order.</summary>
    public static IHtmlContent Spark(IEnumerable<decimal> values, string tone = "brand", int w = 120, int h = 36)
    {
        var v = values.Select(x => (double)x).ToList();
        if (v.Count < 2) v = [0, 0];
        double max = v.Max(), min = Math.Min(0, v.Min()), span = max - min == 0 ? 1 : max - min;
        var pts = v.Select((y, i) => (x: i * (w - 4) / (double)(v.Count - 1) + 2, y: h - 3 - (y - min) / span * (h - 8))).ToList();
        var line = string.Join(" ", pts.Select(p => $"{F(p.x)},{F(p.y)}"));
        var id = "g" + Guid.NewGuid().ToString("N")[..8];
        var last = pts[^1];
        return new HtmlString($"<svg class=\"spark spark-{tone}\" viewBox=\"0 0 {w} {h}\" width=\"{w}\" height=\"{h}\" aria-hidden=\"true\">" +
            $"<defs><linearGradient id=\"{id}\" x1=\"0\" x2=\"0\" y1=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"currentColor\" stop-opacity=\".28\"/><stop offset=\"1\" stop-color=\"currentColor\" stop-opacity=\"0\"/></linearGradient></defs>" +
            $"<polygon fill=\"url(#{id})\" points=\"2,{h - 2} {line} {F(last.x)},{h - 2}\"/>" +
            $"<polyline fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linejoin=\"round\" stroke-linecap=\"round\" points=\"{line}\"/>" +
            $"<circle cx=\"{F(last.x)}\" cy=\"{F(last.y)}\" r=\"3\" fill=\"#fff\" stroke=\"currentColor\" stroke-width=\"2\"/></svg>");
    }

    /// <summary>Mini column chart for stat tiles.</summary>
    public static IHtmlContent Bars(IEnumerable<decimal> values, string tone = "brand", int w = 120, int h = 36)
    {
        var v = values.Select(x => (double)x).ToList();
        if (v.Count == 0) return HtmlString.Empty;
        while (v.Count < 6) v.Insert(0, 0);
        var max = Math.Max(v.Max(), 0.0001); var bw = (w - (v.Count - 1) * 3.0) / v.Count;
        var sb = new System.Text.StringBuilder($"<svg class=\"spark spark-{tone}\" viewBox=\"0 0 {w} {h}\" width=\"{w}\" height=\"{h}\" aria-hidden=\"true\">");
        for (var i = 0; i < v.Count; i++)
        {
            var bh = Math.Max(2, v[i] / max * (h - 2));
            sb.Append($"<rect x=\"{F(i * (bw + 3))}\" y=\"{F(h - bh)}\" width=\"{F(bw)}\" height=\"{F(bh)}\" rx=\"2\" fill=\"currentColor\" opacity=\"{(i == v.Count - 1 ? "1" : ".35")}\"/>");
        }
        return new HtmlString(sb.Append("</svg>").ToString());
    }

    /// <summary>Horizontal segmented bar showing how a total splits into parts.</summary>
    public static IHtmlContent Split(IEnumerable<(string Label, double Value, string Tone)> parts)
    {
        var list = parts.Where(p => p.Value > 0).ToList(); var total = list.Sum(p => p.Value);
        if (total <= 0) return new HtmlString("<div class=\"split\"></div><div class=\"split-legend\"><span>No data yet</span></div>");
        var sb = new System.Text.StringBuilder("<div class=\"split\">");
        foreach (var p in list) sb.Append($"<span class=\"t-{p.Tone}\" style=\"width:{F(p.Value / total * 100)}%\" title=\"{Enc(p.Label)}: {F(p.Value)}\"></span>");
        sb.Append("</div><div class=\"split-legend\">");
        foreach (var p in list) sb.Append($"<span><i class=\"t-{p.Tone}\"></i>{Enc(p.Label)} <b>{F(p.Value)}</b></span>");
        return new HtmlString(sb.Append("</div>").ToString());
    }

    /// <summary>Friendly empty-state illustration (inline SVG in brand colours).</summary>
    public static IHtmlContent EmptyArt(string icon = "inbox") => new HtmlString(
        "<div class=\"empty-art\" aria-hidden=\"true\"><svg viewBox=\"0 0 200 140\">" +
        "<ellipse cx=\"100\" cy=\"124\" rx=\"70\" ry=\"8\" fill=\"#E4E9F2\"/>" +
        "<circle cx=\"38\" cy=\"34\" r=\"14\" fill=\"#FEF5EE\"/><circle cx=\"168\" cy=\"48\" r=\"20\" fill=\"#F0F4FD\"/>" +
        "<circle cx=\"160\" cy=\"18\" r=\"4\" fill=\"#FF8333\" opacity=\".7\"/><circle cx=\"28\" cy=\"88\" r=\"3\" fill=\"#2F73E0\" opacity=\".5\"/>" +
        "<rect x=\"52\" y=\"30\" width=\"96\" height=\"84\" rx=\"14\" fill=\"#fff\" stroke=\"#DCE7FB\" stroke-width=\"2\"/>" +
        "<rect x=\"52\" y=\"30\" width=\"96\" height=\"22\" rx=\"14\" fill=\"#F0F4FD\"/><rect x=\"52\" y=\"44\" width=\"96\" height=\"8\" fill=\"#F0F4FD\"/>" +
        "<circle cx=\"64\" cy=\"41\" r=\"3\" fill=\"#FF8333\"/><circle cx=\"74\" cy=\"41\" r=\"3\" fill=\"#2F73E0\" opacity=\".5\"/>" +
        "<rect x=\"64\" y=\"64\" width=\"52\" height=\"7\" rx=\"3.5\" fill=\"#DCE7FB\"/><rect x=\"64\" y=\"78\" width=\"72\" height=\"7\" rx=\"3.5\" fill=\"#EEF2F9\"/>" +
        "<rect x=\"64\" y=\"92\" width=\"40\" height=\"7\" rx=\"3.5\" fill=\"#FFE3CF\"/>" +
        "<circle cx=\"142\" cy=\"104\" r=\"18\" fill=\"#2F73E0\"/></svg>" +
        $"<i class=\"bi bi-{Enc(icon)}\"></i></div>");
}
