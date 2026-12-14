using JP.Entities.Notifications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Notifications;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications", t =>
        {
            t.HasCheckConstraint("ck_notifications_type", $"type IN ({EnumMemberValueConverter<NotificationType>.ToSqlInList()})");
            t.HasCheckConstraint("ck_notifications_priority", "priority >= 1 AND priority <= 3");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Type)
            .HasColumnName("type")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<NotificationType>())
            .IsRequired();
        builder.Property(x => x.Priority).HasColumnName("priority").HasColumnType("smallint").HasDefaultValue((short)2).IsRequired();
        builder.Property(x => x.ApplicationId).HasColumnName("application_id");
        builder.Property(x => x.MessageId).HasColumnName("message_id");
        builder.Property(x => x.InterviewId).HasColumnName("interview_id");
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
        builder.Property(x => x.Body).HasColumnName("body").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.Payload).HasJsonColumn("payload");
        builder.Property(x => x.DedupeKey).HasColumnName("dedupe_key").HasMaxLength(255).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();
        builder.Property(x => x.ReadAt).HasColumnName("read_at").HasColumnType("datetimeoffset");

        builder.HasIndex(x => new { x.UserId, x.DedupeKey })
            .HasDatabaseName("uq_notifications_user_id_dedupe_key")
            .IsUnique();

        builder.HasIndex(x => new { x.UserId, x.CreatedAt })
            .HasDatabaseName("ix_notifications_user_id_created_at")
            .IsDescending(false, true);

        // Partial index for unread notification counts and badge queries
        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("ix_notifications_user_id_unread")
            .HasFilter("read_at IS NULL");

        builder.HasOne(x => x.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.Notifications)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Message)
            .WithMany(m => m.Notifications)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Interview)
            .WithMany(i => i.Notifications)
            .HasForeignKey(x => x.InterviewId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
