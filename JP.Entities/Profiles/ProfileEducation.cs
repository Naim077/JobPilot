using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Profiles;

/// <summary>
/// Educational history entry for a user's profile (<c>profile_education</c>).
/// </summary>
[Table("profile_education")]
[Index(nameof(UserId))]
public class ProfileEducation : IUserOwnedEntity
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
    [Column("institution")]
    public string Institution { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("degree")]
    public string Degree { get; set; } = string.Empty;

    [MaxLength(200)]
    [Column("field_of_study")]
    public string? FieldOfStudy { get; set; }

    [Column("start_date", TypeName = "date")]
    public DateOnly? StartDate { get; set; }

    [Column("end_date", TypeName = "date")]
    public DateOnly? EndDate { get; set; }

    [MaxLength(50)]
    [Column("grade")]
    public string? Grade { get; set; }

    [Column("description", TypeName = "nvarchar(max)")]
    public string? Description { get; set; }

    [InverseProperty(nameof(AppUser.Educations))]
    public virtual AppUser User { get; set; } = null!;
}
