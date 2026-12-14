using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Applications;

public sealed class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.ToTable("interviews", t =>
        {
            t.HasCheckConstraint("ck_interviews_kind", $"kind IN ({EnumMemberValueConverter<InterviewKind>.ToSqlInList()})");
            t.HasCheckConstraint("ck_interviews_status", $"status IN ({EnumMemberValueConverter<InterviewStatus>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ApplicationId).HasColumnName("application_id").IsRequired();
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<InterviewKind>())
            .IsRequired();
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<InterviewStatus>())
            .HasDefaultValue(InterviewStatus.Proposed)
            .IsRequired();
        builder.Property(x => x.ScheduledAt).HasColumnName("scheduled_at").HasColumnType("datetimeoffset").IsRequired();
        builder.Property(x => x.Timezone).HasColumnName("timezone").HasMaxLength(100).HasDefaultValue("UTC").IsRequired();
        builder.Property(x => x.DurationMinutes).HasColumnName("duration_minutes");
        builder.Property(x => x.JoinUrl).HasColumnName("join_url").HasMaxLength(2048);
        builder.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasMaxLength(50);
        builder.Property(x => x.Location).HasColumnName("location").HasMaxLength(500);
        builder.Property(x => x.SourceMessageId).HasColumnName("source_message_id");
        builder.Property(x => x.CalendarEventId).HasColumnName("calendar_event_id").HasMaxLength(255);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        // Partial index for upcoming dashboard interviews
        builder.HasIndex(x => new { x.UserId, x.ScheduledAt })
            .HasDatabaseName("ix_interviews_user_id_scheduled_at_upcoming")
            .HasFilter("status IN ('proposed', 'confirmed')");

        builder.HasOne(x => x.User)
            .WithMany(u => u.Interviews)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.Interviews)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SourceMessage)
            .WithMany(m => m.Interviews)
            .HasForeignKey(x => x.SourceMessageId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
