using JP.Entities.Notifications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Notifications;

public sealed class NotificationDeliveryConfiguration : IEntityTypeConfiguration<NotificationDelivery>
{
    public void Configure(EntityTypeBuilder<NotificationDelivery> builder)
    {
        builder.ToTable("notification_deliveries", t =>
        {
            t.HasCheckConstraint("ck_notification_deliveries_channel", $"channel IN ({EnumMemberValueConverter<NotificationChannelType>.ToSqlInList()})");
            t.HasCheckConstraint("ck_notification_deliveries_status", $"status IN ({EnumMemberValueConverter<DeliveryStatus>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.NotificationId).HasColumnName("notification_id").IsRequired();
        builder.Property(x => x.Channel)
            .HasColumnName("channel")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<NotificationChannelType>())
            .IsRequired();
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<DeliveryStatus>())
            .HasDefaultValue(DeliveryStatus.Pending)
            .IsRequired();
        builder.Property(x => x.Attempts).HasColumnName("attempts").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.NextAttemptAt).HasColumnName("next_attempt_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.SentAt).HasColumnName("sent_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.LastError).HasColumnName("last_error").HasColumnType("nvarchar(max)");

        builder.HasIndex(x => new { x.Status, x.NextAttemptAt })
            .HasDatabaseName("ix_notification_deliveries_status_next_attempt_at");

        builder.HasOne(x => x.Notification)
            .WithMany(n => n.Deliveries)
            .HasForeignKey(x => x.NotificationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
