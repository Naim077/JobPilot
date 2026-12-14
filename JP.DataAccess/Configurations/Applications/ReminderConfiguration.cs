using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Applications;

public sealed class ReminderConfiguration : IEntityTypeConfiguration<Reminder>
{
    public void Configure(EntityTypeBuilder<Reminder> builder)
    {
        builder.ToTable("reminders", t =>
        {
            t.HasCheckConstraint("ck_reminders_kind", $"kind IN ({EnumMemberValueConverter<ReminderKind>.ToSqlInList()})");
            t.HasCheckConstraint("ck_reminders_state", $"state IN ({EnumMemberValueConverter<ReminderState>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ApplicationId).HasColumnName("application_id");
        builder.Property(x => x.InterviewId).HasColumnName("interview_id");
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ReminderKind>())
            .IsRequired();
        builder.Property(x => x.DueAt).HasColumnName("due_at").HasColumnType("datetimeoffset").IsRequired();
        builder.Property(x => x.State)
            .HasColumnName("state")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ReminderState>())
            .HasDefaultValue(ReminderState.Pending)
            .IsRequired();
        builder.Property(x => x.Payload).HasJsonColumn("payload");
        builder.Property(x => x.FiredAt).HasColumnName("fired_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        // Partial index serving reminder worker UPDLOCK/READPAST polling
        builder.HasIndex(x => x.DueAt)
            .HasDatabaseName("ix_reminders_due_at_pending")
            .HasFilter("state = 'pending'");

        builder.HasOne(x => x.User)
            .WithMany(u => u.Reminders)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.Reminders)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Interview)
            .WithMany(i => i.Reminders)
            .HasForeignKey(x => x.InterviewId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
