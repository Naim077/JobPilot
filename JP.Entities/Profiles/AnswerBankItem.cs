using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Profiles;

/// <summary>
/// Reusable answers to common application form questions (<c>answer_bank</c>).
/// </summary>
[Table("answer_bank")]
[Index(nameof(UserId), nameof(QuestionKey), IsUnique = true)]
public class AnswerBankItem : IUserOwnedEntity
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
    [Column("question_key")]
    public string QuestionKey { get; set; } = string.Empty;

    [Required]
    [Column("question_text", TypeName = "nvarchar(max)")]
    public string QuestionText { get; set; } = string.Empty;

    [Required]
    [Column("answer_text", TypeName = "nvarchar(max)")]
    public string AnswerText { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("category")]
    public string? Category { get; set; }

    [Column("updated_at", TypeName = "datetimeoffset")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.AnswerBankItems))]
    public virtual AppUser User { get; set; } = null!;
}
