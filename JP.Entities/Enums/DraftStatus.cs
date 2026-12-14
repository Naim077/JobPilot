using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="DraftStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum DraftStatus
{
    [EnumMember(Value = "draft")]
    Draft,
    [EnumMember(Value = "needs_approval")]
    NeedsApproval,
    [EnumMember(Value = "approved")]
    Approved,
    [EnumMember(Value = "sending")]
    Sending,
    [EnumMember(Value = "sent")]
    Sent,
    [EnumMember(Value = "failed")]
    Failed,
    [EnumMember(Value = "rejected")]
    Rejected,
}
