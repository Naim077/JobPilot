using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Applications;

public sealed class ApplicationDraftConfiguration : IEntityTypeConfiguration<ApplicationDraft>
{
    public void Configure(EntityTypeBuilder<ApplicationDraft> builder)
    {
        builder.ToTable("application_drafts", t =>
        {
            t.HasCheckConstraint("ck_application_drafts_kind", $"kind IN ({EnumMemberValueConverter<DraftKind>.ToSqlInList()})");
            t.HasCheckConstraint("ck_application_drafts_status", $"status IN ({EnumMemberValueConverter<DraftStatus>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ApplicationId).HasColumnName("application_id").IsRequired();
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<DraftKind>())
            .IsRequired();
        builder.Property(x => x.ToAddresses).HasColumnName("to_addresses").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(500);
        builder.Property(x => x.Body).HasColumnName("body").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.AttachmentDocumentIds).HasColumnName("attachment_document_ids").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<DraftStatus>())
            .HasDefaultValue(DraftStatus.Draft)
            .IsRequired();
        builder.Property(x => x.Model).HasColumnName("model").HasMaxLength(100);
        builder.Property(x => x.PromptVersion).HasColumnName("prompt_version").HasMaxLength(50);
        builder.ComplexProperty(x => x.Grounding, b => b.ToJson("grounding"));
        builder.ComplexProperty(x => x.Flags, b => b.ToJson("flags"));
        builder.Property(x => x.ApprovedAt).HasColumnName("approved_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.SentAt).HasColumnName("sent_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.ProviderMessageId).HasColumnName("provider_message_id").HasMaxLength(255);
        builder.Property(x => x.Error).HasColumnName("error").HasColumnType("nvarchar(max)");

        // SQL Server rowversion optimistic concurrency token
        builder.Property(x => x.Version)
            .HasColumnName("row_version")
            .IsRowVersion();

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.ApplicationId, x.Kind })
            .HasDatabaseName("ix_application_drafts_application_id_kind");

        // Partial unique index preventing duplicate sends of the same draft kind
        builder.HasIndex(x => new { x.ApplicationId, x.Kind })
            .HasDatabaseName("uq_application_drafts_application_id_kind_sent")
            .HasFilter("status = 'sent'")
            .IsUnique();

        builder.HasIndex(x => new { x.UserId, x.Status })
            .HasDatabaseName("ix_application_drafts_user_id_status");

        builder.HasOne(x => x.User)
            .WithMany(u => u.ApplicationDrafts)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.Drafts)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
