using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Discovery;

public sealed class JobSourceConfiguration : IEntityTypeConfiguration<JobSource>
{
    public void Configure(EntityTypeBuilder<JobSource> builder)
    {
        builder.ToTable("job_sources", t =>
        {
            t.HasCheckConstraint("ck_job_sources_kind", $"kind IN ({EnumMemberValueConverter<JobSourceKind>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<JobSourceKind>())
            .IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Config).HasJsonColumn("config").IsRequired();
        builder.Property(x => x.ScheduleCron).HasColumnName("schedule_cron").HasMaxLength(100);
        builder.Property(x => x.IsEnabled).HasColumnName("is_enabled").HasDefaultValue(true).IsRequired();
        builder.Property(x => x.LastRunAt).HasColumnName("last_run_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.LastStatus).HasColumnName("last_status").HasMaxLength(50);
        builder.Property(x => x.LastError).HasColumnName("last_error").HasColumnType("nvarchar(max)");

        builder.HasIndex(x => new { x.IsEnabled, x.LastRunAt })
            .HasDatabaseName("ix_job_sources_is_enabled_last_run_at");

        builder.HasOne(x => x.User)
            .WithMany(u => u.JobSources)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
