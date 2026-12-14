using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Notifications;

/// <summary>
/// Outbound channel delivery attempt and retry state for a notification (<c>notification_deliveries</c>).
/// </summary>
[Table("notification_deliveries")]
[Index(nameof(Status), nameof(NextAttemptAt))]
public class NotificationDelivery
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("notification_id")]
    [ForeignKey(nameof(Notification))]
    public Guid NotificationId { get; set; }

    [Required]
    [Column("channel", TypeName = "nvarchar(64)")]
    public NotificationChannelType Channel { get; set; }

    [Required]
    [Column("status", TypeName = "nvarchar(64)")]
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;

    [Column("attempts")]
    public int Attempts { get; set; } = 0;

    [Column("next_attempt_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? NextAttemptAt { get; set; }

    [Column("sent_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? SentAt { get; set; }

    [Column("last_error", TypeName = "nvarchar(max)")]
    public string? LastError { get; set; }

    [InverseProperty(nameof(Notification.Deliveries))]
    public virtual Notification Notification { get; set; } = null!;
}
