using JP.Entities.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Email;

public sealed class EmailMatchCandidateConfiguration : IEntityTypeConfiguration<EmailMatchCandidate>
{
    public void Configure(EntityTypeBuilder<EmailMatchCandidate> builder)
    {
        builder.ToTable("email_match_candidates");

        builder.HasKey(x => new { x.MessageId, x.ApplicationId });
        builder.Property(x => x.MessageId).HasColumnName("message_id");
        builder.Property(x => x.ApplicationId).HasColumnName("application_id");
        builder.Property(x => x.Score).HasColumnName("score").HasColumnType("numeric(4,3)").HasPrecision(4, 3).IsRequired();
        builder.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(500);

        builder.HasOne(x => x.Message)
            .WithMany(m => m.MatchCandidates)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.EmailMatchCandidates)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
