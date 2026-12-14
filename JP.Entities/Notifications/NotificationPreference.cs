using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Notifications;

/// <summary>
/// Per-user routing mode (immediate, digest, off) per notification type and channel (<c>notification_preferences</c>).
/// Composite primary key: <c>(user_id, type, channel)</c>.
/// </summary>
[Table("notification_preferences")]
[PrimaryKey(nameof(UserId), nameof(Type), nameof(Channel))]
public class NotificationPreference : IUserOwnedEntity
{
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("type", TypeName = "nvarchar(64)")]
    public NotificationType Type { get; set; }

    [Required]
    [Column("channel", TypeName = "nvarchar(64)")]
    public NotificationChannelType Channel { get; set; }

    [Required]
    [Column("mode", TypeName = "nvarchar(64)")]
    public NotificationDeliveryMode Mode { get; set; } = NotificationDeliveryMode.Immediate;

    [InverseProperty(nameof(AppUser.NotificationPreferences))]
    public virtual AppUser User { get; set; } = null!;
}
