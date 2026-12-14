using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="DocumentKind"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum DocumentKind
{
    [EnumMember(Value = "cv")]
    Cv,
    [EnumMember(Value = "cover_letter")]
    CoverLetter,
    [EnumMember(Value = "transcript")]
    Transcript,
    [EnumMember(Value = "certificate")]
    Certificate,
    [EnumMember(Value = "other")]
    Other,
}
