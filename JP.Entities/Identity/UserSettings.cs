using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Identity;

/// <summary>
/// Per-user automation, rate-limit, quiet-hours, and retention settings (<c>user_settings</c>).
/// 1:1 with <see cref="AppUser"/>.
/// </summary>
[Table("user_settings")]
public class UserSettings : IUserOwnedEntity
{
    [Key]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    /// <summary>Global kill switch (SRS FR-10.1). Workers check this before every send or submit.</summary>
    [Column("automation_paused")]
    [Comment("Global kill switch (FR-10.1). Workers read it before every send or submit.")]
    public bool AutomationPaused { get; set; } = false;

    [Required]
    [Column("default_mode", TypeName = "nvarchar(64)")]
    public AutomationMode DefaultMode { get; set; } = AutomationMode.Review;

    [Range(0, 10000)]
    [Column("daily_email_cap")]
    public int DailyEmailCap { get; set; } = 20;

    [Range(0, 86400)]
    [Column("min_send_gap_seconds")]
    public int MinSendGapSeconds { get; set; } = 120;

    [Column("quiet_hours_start", TypeName = "time")]
    public TimeOnly? QuietHoursStart { get; set; }

    [Column("quiet_hours_end", TypeName = "time")]
    public TimeOnly? QuietHoursEnd { get; set; }

    [Required]
    [Column("digest_frequency", TypeName = "nvarchar(64)")]
    public DigestFrequency DigestFrequency { get; set; } = DigestFrequency.Daily;

    [Range(1, 3650)]
    [Column("snippet_retention_days")]
    public int SnippetRetentionDays { get; set; } = 90;

    [Column("store_full_bodies")]
    public bool StoreFullBodies { get; set; } = false;

    [Column("updated_at", TypeName = "datetimeoffset")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.Settings))]
    public virtual AppUser User { get; set; } = null!;
}
