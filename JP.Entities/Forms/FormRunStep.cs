using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Forms;

/// <summary>
/// Individual page/step within a multi-step web form run (<c>form_run_steps</c>).
/// </summary>
[Table("form_run_steps")]
[Index(nameof(FormRunId), nameof(StepNo), IsUnique = true)]
public class FormRunStep
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("form_run_id")]
    [ForeignKey(nameof(FormRun))]
    public Guid FormRunId { get; set; }

    [Column("step_no")]
    public int StepNo { get; set; }

    [Required]
    [MaxLength(2048)]
    [Column("page_url")]
    public string PageUrl { get; set; } = string.Empty;

    /// <summary>JSONB array of detected and mapped form fields (label, selector, mapped_from, confidence, value).</summary>
    [Column("fields", TypeName = "nvarchar(max)")]
    public List<FormFieldMapping> Fields { get; set; } = [];

    [MaxLength(512)]
    [Column("screenshot_storage_key")]
    public string? ScreenshotStorageKey { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("status")]
    public string Status { get; set; } = string.Empty;

    [Column("error", TypeName = "nvarchar(max)")]
    public string? Error { get; set; }

    [InverseProperty(nameof(FormRun.Steps))]
    public virtual FormRun FormRun { get; set; } = null!;
}
