using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Operations;

/// <summary>
/// Daily per-user rate-limit and token usage counter (<c>usage_counters</c>).
/// Composite primary key: <c>(user_id, day)</c>, where <c>day</c> is evaluated in the user's local timezone.
/// </summary>
[Table("usage_counters")]
[PrimaryKey(nameof(UserId), nameof(Day))]
public class UsageCounter : IUserOwnedEntity
{
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Column("day", TypeName = "date")]
    public DateOnly Day { get; set; }

    [Column("emails_sent")]
    public int EmailsSent { get; set; } = 0;

    [Column("forms_submitted")]
    public int FormsSubmitted { get; set; } = 0;

    [Column("llm_tokens", TypeName = "bigint")]
    public long LlmTokens { get; set; } = 0;

    [InverseProperty(nameof(AppUser.UsageCounters))]
    public virtual AppUser User { get; set; } = null!;
}
