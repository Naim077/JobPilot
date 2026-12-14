using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Forms;

/// <summary>
/// Shared platform-wide ATS/career-site form selector template (<c>form_templates</c>).
/// </summary>
[Table("form_templates")]
[Index(nameof(Domain), nameof(Version), IsUnique = true)]
public class FormTemplate
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [MaxLength(255)]
    [Column("domain")]
    public string Domain { get; set; } = string.Empty;

    [Required]
    [Column("platform", TypeName = "nvarchar(64)")]
    public FormPlatform Platform { get; set; }

    [Column("version")]
    public int Version { get; set; } = 1;

    [Column("mapping", TypeName = "nvarchar(max)")]
    public FormTemplateMapping Mapping { get; set; } = new();

    [Column("is_enabled")]
    public bool IsEnabled { get; set; } = true;

    [Column("success_count")]
    public int SuccessCount { get; set; } = 0;

    [Column("failure_count")]
    public int FailureCount { get; set; } = 0;

    [Column("updated_at", TypeName = "datetimeoffset")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(FormRun.Template))]
    public virtual ICollection<FormRun> FormRuns { get; set; } = new List<FormRun>();
}
