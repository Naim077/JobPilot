using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="EmailProvider"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum EmailProvider
{
    [EnumMember(Value = "google")]
    Google,
    [EnumMember(Value = "microsoft")]
    Microsoft,
}
