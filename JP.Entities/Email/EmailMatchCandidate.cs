using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Applications;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Email;

/// <summary>
/// Candidate application matches surfaced to the user when an email thread match is ambiguous (<c>email_match_candidates</c>).
/// Composite primary key: <c>(message_id, application_id)</c>.
/// </summary>
[Table("email_match_candidates")]
[PrimaryKey(nameof(MessageId), nameof(ApplicationId))]
public class EmailMatchCandidate
{
    [Column("message_id")]
    [ForeignKey(nameof(Message))]
    public Guid MessageId { get; set; }

    [Column("application_id")]
    [ForeignKey(nameof(Application))]
    public Guid ApplicationId { get; set; }

    [Precision(4, 3)]
    [Column("score", TypeName = "numeric(4,3)")]
    public decimal Score { get; set; }

    [MaxLength(500)]
    [Column("reason")]
    public string? Reason { get; set; }

    [InverseProperty(nameof(EmailMessage.MatchCandidates))]
    public virtual EmailMessage Message { get; set; } = null!;

    [InverseProperty(nameof(Application.EmailMatchCandidates))]
    public virtual Application Application { get; set; } = null!;
}
