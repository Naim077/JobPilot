using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Applications;
using JP.Entities.Identity;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Forms;

/// <summary>
/// Headless browser form-filling execution attempt (<c>form_runs</c>).
/// </summary>
[Table("form_runs")]
[Index(nameof(ApplicationId), nameof(StartedAt), IsDescending = [false, true])]
[Index(nameof(Status))]
public class FormRun : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("application_id")]
    [ForeignKey(nameof(Application))]
    public Guid ApplicationId { get; set; }

    [Required]
    [MaxLength(2048)]
    [Column("url")]
    public string Url { get; set; } = string.Empty;

    [Required]
    [Column("status", TypeName = "nvarchar(64)")]
    public FormRunStatus Status { get; set; } = FormRunStatus.Queued;

    [Column("needs_action_reason", TypeName = "nvarchar(64)")]
    public NeedsActionReason? NeedsActionReason { get; set; }

    [Column("template_id")]
    [ForeignKey(nameof(Template))]
    public Guid? TemplateId { get; set; }

    [MaxLength(150)]
    [Column("worker_id")]
    public string? WorkerId { get; set; }

    [Column("started_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? StartedAt { get; set; }

    [Column("finished_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? FinishedAt { get; set; }

    [MaxLength(512)]
    [Column("confirmation_storage_key")]
    public string? ConfirmationStorageKey { get; set; }

    [Column("confirmation_text", TypeName = "nvarchar(max)")]
    public string? ConfirmationText { get; set; }

    [MaxLength(100)]
    [Column("error_code")]
    public string? ErrorCode { get; set; }

    [Column("error_detail", TypeName = "nvarchar(max)")]
    public string? ErrorDetail { get; set; }

    [InverseProperty(nameof(AppUser.FormRuns))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Application.FormRuns))]
    public virtual Application Application { get; set; } = null!;

    [InverseProperty(nameof(FormTemplate.FormRuns))]
    public virtual FormTemplate? Template { get; set; }

    [InverseProperty(nameof(FormRunStep.FormRun))]
    public virtual ICollection<FormRunStep> Steps { get; set; } = new List<FormRunStep>();
}
