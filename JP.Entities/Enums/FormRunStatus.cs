using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="FormRunStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum FormRunStatus
{
    [EnumMember(Value = "queued")]
    Queued,
    [EnumMember(Value = "running")]
    Running,
    [EnumMember(Value = "awaiting_approval")]
    AwaitingApproval,
    [EnumMember(Value = "submitting")]
    Submitting,
    [EnumMember(Value = "submitted")]
    Submitted,
    [EnumMember(Value = "needs_user_action")]
    NeedsUserAction,
    [EnumMember(Value = "failed")]
    Failed,
}
