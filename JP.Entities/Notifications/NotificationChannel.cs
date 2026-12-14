using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Notifications;

/// <summary>
/// User-configured notification delivery endpoint (<c>notification_channels</c>).
/// Push subscriptions, chat IDs, and phone numbers are encrypted in <c>endpoint_enc</c> (<c>bytea</c>).
/// </summary>
[Table("notification_channels")]
[Index(nameof(UserId), nameof(Channel), IsUnique = true)]
public class NotificationChannel : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("channel", TypeName = "nvarchar(64)")]
    public NotificationChannelType Channel { get; set; }

    /// <summary>Application-encrypted push subscription JSON, Telegram chat ID, or SMS number (<c>bytea</c>).</summary>
    [Column("endpoint_enc", TypeName = "varbinary(max)")]
    [Comment("Encrypted push endpoint, chat id, or phone number protected via ASP.NET Core Data Protection.")]
    public byte[]? EndpointEnc { get; set; }

    [Column("is_enabled")]
    public bool IsEnabled { get; set; } = true;

    [Column("verified_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? VerifiedAt { get; set; }

    [InverseProperty(nameof(AppUser.NotificationChannels))]
    public virtual AppUser User { get; set; } = null!;
}
