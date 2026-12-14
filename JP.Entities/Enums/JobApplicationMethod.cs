using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="JobApplicationMethod"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum JobApplicationMethod
{
    [EnumMember(Value = "email")]
    Email,
    [EnumMember(Value = "web_form")]
    WebForm,
    [EnumMember(Value = "external_portal")]
    ExternalPortal,
    [EnumMember(Value = "unknown")]
    Unknown,
}
