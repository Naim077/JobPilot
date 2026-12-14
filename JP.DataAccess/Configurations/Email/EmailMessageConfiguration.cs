using JP.Entities.Email;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Email;

public sealed class EmailMessageConfiguration : IEntityTypeConfiguration<EmailMessage>
{
    public void Configure(EntityTypeBuilder<EmailMessage> builder)
    {
        builder.ToTable("email_messages", t =>
        {
            t.HasCheckConstraint("ck_email_messages_direction", $"direction IN ({EnumMemberValueConverter<MessageDirection>.ToSqlInList()})");
            t.HasCheckConstraint("ck_email_messages_classification", $"classification IS NULL OR classification IN ({EnumMemberValueConverter<EmailClassification>.ToSqlInList()})");
            t.HasCheckConstraint("ck_email_messages_match_status", $"match_status IN ({EnumMemberValueConverter<EmailMatchStatus>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ThreadId).HasColumnName("thread_id").IsRequired();
        builder.Property(x => x.ConnectedAccountId).HasColumnName("connected_account_id").IsRequired();
        builder.Property(x => x.ProviderMessageId).HasColumnName("provider_message_id").HasMaxLength(255).IsRequired();
        builder.Property(x => x.Direction)
            .HasColumnName("direction")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<MessageDirection>())
            .IsRequired();
        builder.Property(x => x.FromAddress).HasColumnName("from_address").HasMaxLength(320).IsRequired();
        builder.Property(x => x.ToAddresses).HasColumnName("to_addresses").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(1000);
        builder.Property(x => x.Snippet).HasColumnName("snippet").HasMaxLength(300);
        builder.Property(x => x.ReceivedAt).HasColumnName("received_at").HasColumnType("datetimeoffset").IsRequired();
        builder.Property(x => x.Classification)
            .HasColumnName("classification")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<EmailClassification>());
        builder.Property(x => x.ClassificationConfidence).HasColumnName("classification_confidence").HasColumnType("numeric(4,3)").HasPrecision(4, 3);
        builder.Property(x => x.MatchStatus)
            .HasColumnName("match_status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<EmailMatchStatus>())
            .HasDefaultValue(EmailMatchStatus.Unmatched)
            .IsRequired();
        builder.Property(x => x.MatchConfidence).HasColumnName("match_confidence").HasColumnType("numeric(4,3)").HasPrecision(4, 3);
        builder.ComplexProperty(x => x.Extracted, b => b.ToJson("extracted"));
        builder.Property(x => x.BodyStorageKey).HasColumnName("body_storage_key").HasMaxLength(512);
        builder.Property(x => x.ProcessedAt).HasColumnName("processed_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.ConnectedAccountId, x.ProviderMessageId })
            .HasDatabaseName("uq_email_messages_account_provider_message")
            .IsUnique();

        builder.HasIndex(x => new { x.UserId, x.ReceivedAt })
            .HasDatabaseName("ix_email_messages_user_id_received_at")
            .IsDescending(false, true);

        builder.HasIndex(x => new { x.ThreadId, x.ReceivedAt })
            .HasDatabaseName("ix_email_messages_thread_id_received_at");

        // Partial index serving Inbox Needing Review (ambiguous and unmatched messages)
        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("ix_email_messages_user_id_needs_review")
            .HasFilter("match_status IN ('ambiguous', 'unmatched')");

        builder.HasOne(x => x.User)
            .WithMany(u => u.EmailMessages)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Thread)
            .WithMany(t => t.Messages)
            .HasForeignKey(x => x.ThreadId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ConnectedAccount)
            .WithMany(a => a.EmailMessages)
            .HasForeignKey(x => x.ConnectedAccountId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
