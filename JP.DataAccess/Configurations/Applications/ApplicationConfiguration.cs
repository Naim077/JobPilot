using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Applications;

public sealed class ApplicationConfiguration : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.ToTable("applications", t =>
        {
            t.HasCheckConstraint("ck_applications_method", $"method IN ({EnumMemberValueConverter<ApplicationSubmissionMethod>.ToSqlInList()})");
            t.HasCheckConstraint("ck_applications_status", $"status IN ({EnumMemberValueConverter<ApplicationStatus>.ToSqlInList()})");
            t.HasCheckConstraint("ck_applications_source", $"source IN ({EnumMemberValueConverter<ApplicationSource>.ToSqlInList()})");
            t.HasCheckConstraint("ck_applications_mode_used", $"mode_used IN ({EnumMemberValueConverter<ApplicationModeUsed>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.PostingId).HasColumnName("posting_id");
        builder.Property(x => x.CompanyId).HasColumnName("company_id").IsRequired();
        builder.Property(x => x.RoleTitle).HasColumnName("role_title").HasMaxLength(300).IsRequired();
        builder.Property(x => x.Method)
            .HasColumnName("method")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ApplicationSubmissionMethod>())
            .IsRequired();
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ApplicationStatus>())
            .HasDefaultValue(ApplicationStatus.Draft)
            .IsRequired();
        builder.Property(x => x.Source)
            .HasColumnName("source")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ApplicationSource>())
            .HasDefaultValue(ApplicationSource.System)
            .IsRequired();
        builder.Property(x => x.ModeUsed)
            .HasColumnName("mode_used")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ApplicationModeUsed>())
            .HasDefaultValue(ApplicationModeUsed.Review)
            .IsRequired();
        builder.Property(x => x.RuleId).HasColumnName("rule_id");
        builder.Property(x => x.CvDocumentId).HasColumnName("cv_document_id");
        builder.Property(x => x.ContactId).HasColumnName("contact_id");
        builder.Property(x => x.AppliedAt).HasColumnName("applied_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.LastActivityAt).HasColumnName("last_activity_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();
        builder.Property(x => x.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(64).IsRequired();
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("nvarchar(max)");

        // SQL Server rowversion optimistic concurrency token
        builder.Property(x => x.Version)
            .HasColumnName("row_version")
            .IsRowVersion();

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();
        builder.Property(x => x.DeletedAt).HasColumnName("deleted_at").HasColumnType("datetimeoffset");

        // Partial UQ (user_id, posting_id) where posting_id is not null
        builder.HasIndex(x => new { x.UserId, x.PostingId })
            .HasDatabaseName("uq_applications_user_id_posting_id")
            .HasFilter("posting_id IS NOT NULL")
            .IsUnique();

        builder.HasIndex(x => x.IdempotencyKey)
            .HasDatabaseName("uq_applications_idempotency_key")
            .IsUnique();

        builder.HasIndex(x => new { x.UserId, x.Status, x.LastActivityAt })
            .HasDatabaseName("ix_applications_user_id_status_last_activity_at")
            .IsDescending(false, false, true);

        builder.HasIndex(x => new { x.UserId, x.CompanyId })
            .HasDatabaseName("ix_applications_user_id_company_id");

        builder.HasIndex(x => new { x.UserId, x.AppliedAt })
            .HasDatabaseName("ix_applications_user_id_applied_at")
            .IsDescending(false, true);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Applications)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Posting)
            .WithOne(p => p.Application)
            .HasForeignKey<Application>(x => x.PostingId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Company)
            .WithMany(c => c.Applications)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Rule)
            .WithMany(r => r.Applications)
            .HasForeignKey(x => x.RuleId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.CvDocument)
            .WithMany()
            .HasForeignKey(x => x.CvDocumentId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Contact)
            .WithMany()
            .HasForeignKey(x => x.ContactId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
