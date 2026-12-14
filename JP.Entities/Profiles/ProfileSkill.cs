using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;

namespace JP.Entities.Profiles;

/// <summary>
/// Candidate skill with case-insensitive uniqueness per user (<c>profile_skills</c>).
/// Enforced in PostgreSQL via unique expression index on <c>(user_id, lower(name))</c>.
/// </summary>
[Table("profile_skills")]
public class ProfileSkill : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(120)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("category")]
    public string? Category { get; set; }

    [Range(1, 5)]
    [Column("level", TypeName = "smallint")]
    public short? Level { get; set; }

    [InverseProperty(nameof(AppUser.Skills))]
    public virtual AppUser User { get; set; } = null!;
}
