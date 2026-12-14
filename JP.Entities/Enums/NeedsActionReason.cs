using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="NeedsActionReason"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum NeedsActionReason
{
    [EnumMember(Value = "captcha")]
    Captcha,
    [EnumMember(Value = "login")]
    Login,
    [EnumMember(Value = "mfa")]
    Mfa,
    [EnumMember(Value = "unsupported_widget")]
    UnsupportedWidget,
    [EnumMember(Value = "other")]
    Other,
}
