using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ApplicationStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ApplicationStatus
{
    [EnumMember(Value = "draft")]
    Draft,
    [EnumMember(Value = "needs_approval")]
    NeedsApproval,
    [EnumMember(Value = "needs_user_action")]
    NeedsUserAction,
    [EnumMember(Value = "applied")]
    Applied,
    [EnumMember(Value = "acknowledged")]
    Acknowledged,
    [EnumMember(Value = "under_review")]
    UnderReview,
    [EnumMember(Value = "interview_scheduled")]
    InterviewScheduled,
    [EnumMember(Value = "interviewed")]
    Interviewed,
    [EnumMember(Value = "offer")]
    Offer,
    [EnumMember(Value = "rejected")]
    Rejected,
    [EnumMember(Value = "withdrawn")]
    Withdrawn,
    [EnumMember(Value = "no_response")]
    NoResponse,
}
