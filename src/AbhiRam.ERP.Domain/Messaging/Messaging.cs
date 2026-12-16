using System.ComponentModel.DataAnnotations;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.HR;

namespace AbhiRam.ERP.Domain.Messaging;

public enum ConversationKind { Direct = 1, Group = 2, Meeting = 3 }

/// <summary>A team conversation in the inbox. A meeting is a conversation with a time, so its agenda and follow-up stay together.</summary>
public class Conversation : CompanyEntity
{
    [StringLength(200)] public string? Title { get; set; }
    public ConversationKind Kind { get; set; } = ConversationKind.Direct;
    public DateTime LastMessageAtUtc { get; set; }
    [StringLength(300)] public string? LastMessagePreview { get; set; }
    public long? LastSenderEmployeeId { get; set; }

    // Meeting details (Kind = Meeting)
    public DateTime? MeetingStartUtc { get; set; }
    [Range(5, 480)] public int? MeetingMinutes { get; set; }
    [StringLength(400)] public string? MeetingLocation { get; set; }

    public List<ConversationMember> Members { get; set; } = [];
    public List<Message> Messages { get; set; } = [];
}

public class ConversationMember : CompanyEntity
{
    public long ConversationId { get; set; }
    public Conversation? Conversation { get; set; }
    public long EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateTime? LastReadAtUtc { get; set; }
    public bool IsStarred { get; set; }
    public bool IsArchived { get; set; }
}

public class Message : CompanyEntity
{
    public long ConversationId { get; set; }
    public Conversation? Conversation { get; set; }
    public long SenderEmployeeId { get; set; }
    public Employee? Sender { get; set; }
    [Required, StringLength(8000), Multiline] public string Body { get; set; } = "";
    public DateTime SentAtUtc { get; set; }
}
