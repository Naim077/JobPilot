using JP.Entities.Operations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Operations;

public sealed class UsageCounterConfiguration : IEntityTypeConfiguration<UsageCounter>
{
    public void Configure(EntityTypeBuilder<UsageCounter> builder)
    {
        builder.ToTable("usage_counters");

        builder.HasKey(x => new { x.UserId, x.Day });
        builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.Day).HasColumnName("day").HasColumnType("date");
        builder.Property(x => x.EmailsSent).HasColumnName("emails_sent").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.FormsSubmitted).HasColumnName("forms_submitted").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.LlmTokens).HasColumnName("llm_tokens").HasColumnType("bigint").HasDefaultValue(0L).IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(u => u.UsageCounters)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
