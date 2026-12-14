using JP.Entities.Forms;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Forms;

public sealed class FormRunConfiguration : IEntityTypeConfiguration<FormRun>
{
    public void Configure(EntityTypeBuilder<FormRun> builder)
    {
        builder.ToTable("form_runs", t =>
        {
            t.HasCheckConstraint("ck_form_runs_status", $"status IN ({EnumMemberValueConverter<FormRunStatus>.ToSqlInList()})");
            t.HasCheckConstraint("ck_form_runs_needs_action_reason", $"needs_action_reason IS NULL OR needs_action_reason IN ({EnumMemberValueConverter<NeedsActionReason>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ApplicationId).HasColumnName("application_id").IsRequired();
        builder.Property(x => x.Url).HasColumnName("url").HasMaxLength(2048).IsRequired();
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<FormRunStatus>())
            .HasDefaultValue(FormRunStatus.Queued)
            .IsRequired();
        builder.Property(x => x.NeedsActionReason)
            .HasColumnName("needs_action_reason")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<NeedsActionReason>());
        builder.Property(x => x.TemplateId).HasColumnName("template_id");
        builder.Property(x => x.WorkerId).HasColumnName("worker_id").HasMaxLength(150);
        builder.Property(x => x.StartedAt).HasColumnName("started_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.FinishedAt).HasColumnName("finished_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.ConfirmationStorageKey).HasColumnName("confirmation_storage_key").HasMaxLength(512);
        builder.Property(x => x.ConfirmationText).HasColumnName("confirmation_text").HasColumnType("nvarchar(max)");
        builder.Property(x => x.ErrorCode).HasColumnName("error_code").HasMaxLength(100);
        builder.Property(x => x.ErrorDetail).HasColumnName("error_detail").HasColumnType("nvarchar(max)");

        builder.HasIndex(x => new { x.ApplicationId, x.StartedAt })
            .HasDatabaseName("ix_form_runs_application_id_started_at")
            .IsDescending(false, true);

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("ix_form_runs_status");

        builder.HasOne(x => x.User)
            .WithMany(u => u.FormRuns)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.FormRuns)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Template)
            .WithMany(t => t.FormRuns)
            .HasForeignKey(x => x.TemplateId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
