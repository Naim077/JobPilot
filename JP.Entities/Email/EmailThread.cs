using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Applications;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Email;

/// <summary>
/// Provider email conversation thread linked to at most one application (<c>email_threads</c>).
/// </summary>
[Table("email_threads")]
[Index(nameof(ConnectedAccountId), nameof(ProviderThreadId), IsUnique = true)]
[Index(nameof(ApplicationId))]
public class EmailThread : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("connected_account_id")]
    [ForeignKey(nameof(ConnectedAccount))]
    public Guid ConnectedAccountId { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("provider_thread_id")]
    public string ProviderThreadId { get; set; } = string.Empty;

    [Column("application_id")]
    [ForeignKey(nameof(Application))]
    public Guid? ApplicationId { get; set; }

    [MaxLength(1000)]
    [Column("subject")]
    public string? Subject { get; set; }

    [Column("last_message_at", TypeName = "datetimeoffset")]
    public DateTimeOffset LastMessageAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.EmailThreads))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(ConnectedAccount.EmailThreads))]
    public virtual ConnectedAccount ConnectedAccount { get; set; } = null!;

    [InverseProperty(nameof(Application.EmailThreads))]
    public virtual Application? Application { get; set; }

    [InverseProperty(nameof(EmailMessage.Thread))]
    public virtual ICollection<EmailMessage> Messages { get; set; } = new List<EmailMessage>();
}
