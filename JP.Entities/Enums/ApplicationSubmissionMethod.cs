using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ApplicationSubmissionMethod"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ApplicationSubmissionMethod
{
    [EnumMember(Value = "email")]
    Email,
    [EnumMember(Value = "web_form")]
    WebForm,
    [EnumMember(Value = "external_portal")]
    ExternalPortal,
    [EnumMember(Value = "manual")]
    Manual,
}
