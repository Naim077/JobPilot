using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="EmailClassification"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum EmailClassification
{
    [EnumMember(Value = "confirmation")]
    Confirmation,
    [EnumMember(Value = "acknowledgment")]
    Acknowledgment,
    [EnumMember(Value = "info_request")]
    InfoRequest,
    [EnumMember(Value = "assessment_invite")]
    AssessmentInvite,
    [EnumMember(Value = "interview_invite")]
    InterviewInvite,
    [EnumMember(Value = "call_request")]
    CallRequest,
    [EnumMember(Value = "offer")]
    Offer,
    [EnumMember(Value = "rejection")]
    Rejection,
    [EnumMember(Value = "other_job_related")]
    OtherJobRelated,
    [EnumMember(Value = "irrelevant")]
    Irrelevant,
}
