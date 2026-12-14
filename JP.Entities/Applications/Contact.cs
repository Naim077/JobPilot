using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Discovery;
using JP.Entities.Identity;
using JP.Entities.Enums;

namespace JP.Entities.Applications;

/// <summary>
/// Recruiter or HR contact associated with a company and user (<c>contacts</c>).
/// Enforces partial unique index on <c>(user_id, email)</c> where <c>email IS NOT NULL</c>.
/// </summary>
[Table("contacts")]
public class Contact : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("company_id")]
    [ForeignKey(nameof(Company))]
    public Guid CompanyId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(320)]
    [Column("email", TypeName = "nvarchar(320)")]
    public string? Email { get; set; }

    [MaxLength(50)]
    [Column("phone")]
    public string? Phone { get; set; }

    [MaxLength(200)]
    [Column("job_title")]
    public string? JobTitle { get; set; }

    [Required]
    [Column("source", TypeName = "nvarchar(64)")]
    public ContactSource Source { get; set; } = ContactSource.Manual;

    [InverseProperty(nameof(AppUser.Contacts))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Company.Contacts))]
    public virtual Company Company { get; set; } = null!;
}
