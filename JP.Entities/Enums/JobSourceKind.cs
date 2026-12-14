using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="JobSourceKind"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum JobSourceKind
{
    [EnumMember(Value = "rss")]
    Rss,
    [EnumMember(Value = "api")]
    Api,
    [EnumMember(Value = "career_page")]
    CareerPage,
    [EnumMember(Value = "manual_url")]
    ManualUrl,
    [EnumMember(Value = "email_forward")]
    EmailForward,
}
