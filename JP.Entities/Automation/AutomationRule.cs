using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Applications;
using JP.Entities.Identity;
using JP.Entities.Profiles;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Automation;

/// <summary>
/// User-defined rule governing review vs. auto-apply behavior (<c>automation_rules</c>).
/// Uses PostgreSQL <c>xmin</c> system column for optimistic concurrency.
/// </summary>
[Table("automation_rules")]
[Index(nameof(UserId), nameof(IsActive))]
public class AutomationRule : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Required]
    [Column("mode", TypeName = "nvarchar(64)")]
    public AutomationMode Mode { get; set; } = AutomationMode.Review;

    [Column("conditions", TypeName = "nvarchar(max)")]
    public RuleConditions Conditions { get; set; } = new();

    [Range(0, 100)]
    [Column("min_match_score", TypeName = "smallint")]
    public short? MinMatchScore { get; set; }

    [Column("allowed_methods", TypeName = "nvarchar(max)")]
    public List<string> AllowedMethods { get; set; } = [];

    [Column("daily_cap")]
    public int? DailyCap { get; set; }

    [Column("default_cv_document_id")]
    [ForeignKey(nameof(DefaultCvDocument))]
    public Guid? DefaultCvDocumentId { get; set; }

    [MaxLength(100)]
    [Column("template_key")]
    public string? TemplateKey { get; set; }

    /// <summary>Optimistic concurrency token mapped to SQL Server <c>rowversion</c>.</summary>
    [Timestamp]
    [Column("row_version")]
    public byte[]? Version { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("updated_at", TypeName = "datetimeoffset")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.AutomationRules))]
    public virtual AppUser User { get; set; } = null!;

    public virtual Document? DefaultCvDocument { get; set; }

    [InverseProperty(nameof(Application.Rule))]
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
}
