using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="NotificationChannelType"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum NotificationChannelType
{
    [EnumMember(Value = "in_app")]
    InApp,
    [EnumMember(Value = "web_push")]
    WebPush,
    [EnumMember(Value = "email")]
    Email,
    [EnumMember(Value = "telegram")]
    Telegram,
    [EnumMember(Value = "sms")]
    Sms,
}
