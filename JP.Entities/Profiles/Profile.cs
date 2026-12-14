using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.ValueObjects;

namespace JP.Entities.Profiles;

/// <summary>
/// Candidate profile and personal metadata (<c>profiles</c>). 1:1 with <see cref="AppUser"/>.
/// </summary>
[Table("profiles")]
public class Profile : IUserOwnedEntity
{
    [Key]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("phone")]
    public string? Phone { get; set; }

    [MaxLength(120)]
    [Column("city")]
    public string? City { get; set; }

    [MaxLength(120)]
    [Column("country")]
    public string? Country { get; set; }

    [MaxLength(300)]
    [Column("headline")]
    public string? Headline { get; set; }

    [Column("summary", TypeName = "nvarchar(max)")]
    public string? Summary { get; set; }

    /// <summary>JSONB object containing GitHub, LinkedIn, portfolio, and website URLs.</summary>
    [Column("links", TypeName = "nvarchar(max)")]
    public ProfileLinks Links { get; set; } = new();

    [MaxLength(200)]
    [Column("work_authorization")]
    public string? WorkAuthorization { get; set; }

    [Column("updated_at", TypeName = "datetimeoffset")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.Profile))]
    public virtual AppUser User { get; set; } = null!;
}
