using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="AutomationMode"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum AutomationMode
{
    [EnumMember(Value = "review")]
    Review,
    [EnumMember(Value = "auto")]
    Auto,
}
