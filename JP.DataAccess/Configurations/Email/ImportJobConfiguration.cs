using JP.Entities.Email;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Email;

public sealed class ImportJobConfiguration : IEntityTypeConfiguration<ImportJob>
{
    public void Configure(EntityTypeBuilder<ImportJob> builder)
    {
        builder.ToTable("import_jobs", t =>
        {
            t.HasCheckConstraint("ck_import_jobs_kind", $"kind IN ({EnumMemberValueConverter<ImportJobKind>.ToSqlInList()})");
            t.HasCheckConstraint("ck_import_jobs_status", $"status IN ({EnumMemberValueConverter<ImportJobStatus>.ToSqlInList()})");
            t.HasCheckConstraint("ck_import_jobs_progress", "progress >= 0 AND progress <= 100");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ConnectedAccountId).HasColumnName("connected_account_id").IsRequired();
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ImportJobKind>())
            .HasDefaultValue(ImportJobKind.MailboxHistory)
            .IsRequired();
        builder.Property(x => x.RangeFrom).HasColumnName("range_from").HasColumnType("datetimeoffset").IsRequired();
        builder.Property(x => x.RangeTo).HasColumnName("range_to").HasColumnType("datetimeoffset").IsRequired();
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ImportJobStatus>())
            .HasDefaultValue(ImportJobStatus.Queued)
            .IsRequired();
        builder.Property(x => x.Progress).HasColumnName("progress").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.FoundCount).HasColumnName("found_count").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.Error).HasColumnName("error").HasColumnType("nvarchar(max)");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();
        builder.Property(x => x.FinishedAt).HasColumnName("finished_at").HasColumnType("datetimeoffset");

        builder.HasIndex(x => new { x.UserId, x.CreatedAt })
            .HasDatabaseName("ix_import_jobs_user_id_created_at")
            .IsDescending(false, true);

        builder.HasOne(x => x.User)
            .WithMany(u => u.ImportJobs)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.ConnectedAccount)
            .WithMany(a => a.ImportJobs)
            .HasForeignKey(x => x.ConnectedAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
