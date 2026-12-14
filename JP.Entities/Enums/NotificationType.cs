using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="NotificationType"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum NotificationType
{
    [EnumMember(Value = "reply_received")]
    ReplyReceived,
    [EnumMember(Value = "interview_invite")]
    InterviewInvite,
    [EnumMember(Value = "call_scheduled")]
    CallScheduled,
    [EnumMember(Value = "call_reminder")]
    CallReminder,
    [EnumMember(Value = "assessment")]
    Assessment,
    [EnumMember(Value = "offer")]
    Offer,
    [EnumMember(Value = "rejection")]
    Rejection,
    [EnumMember(Value = "needs_approval")]
    NeedsApproval,
    [EnumMember(Value = "needs_user_action")]
    NeedsUserAction,
    [EnumMember(Value = "followup_due")]
    FollowupDue,
    [EnumMember(Value = "digest")]
    Digest,
    [EnumMember(Value = "system_alert")]
    SystemAlert,
}
