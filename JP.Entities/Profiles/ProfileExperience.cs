using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Profiles;

/// <summary>
/// Work experience entry for a user's profile (<c>profile_experience</c>).
/// </summary>
[Table("profile_experience")]
[Index(nameof(UserId))]
public class ProfileExperience : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(250)]
    [Column("company")]
    public string Company { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("start_date", TypeName = "date")]
    public DateOnly? StartDate { get; set; }

    [Column("end_date", TypeName = "date")]
    public DateOnly? EndDate { get; set; }

    [Column("is_current")]
    public bool IsCurrent { get; set; } = false;

    [Column("description", TypeName = "nvarchar(max)")]
    public string? Description { get; set; }

    [InverseProperty(nameof(AppUser.Experiences))]
    public virtual AppUser User { get; set; } = null!;
}
