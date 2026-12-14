using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Profiles;

/// <summary>
/// Portfolio or academic project entry (<c>profile_projects</c>).
/// </summary>
[Table("profile_projects")]
[Index(nameof(UserId))]
public class ProfileProject : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2048)]
    [Column("url")]
    public string? Url { get; set; }

    [Column("description", TypeName = "nvarchar(max)")]
    public string? Description { get; set; }

    [Column("technologies", TypeName = "nvarchar(max)")]
    public List<string> Technologies { get; set; } = [];

    [InverseProperty(nameof(AppUser.Projects))]
    public virtual AppUser User { get; set; } = null!;
}
