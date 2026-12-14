using JP.Entities.Notifications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Notifications;

public sealed class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.ToTable("notification_preferences", t =>
        {
            t.HasCheckConstraint("ck_notification_preferences_type", $"type IN ({EnumMemberValueConverter<NotificationType>.ToSqlInList()})");
            t.HasCheckConstraint("ck_notification_preferences_channel", $"channel IN ({EnumMemberValueConverter<NotificationChannelType>.ToSqlInList()})");
            t.HasCheckConstraint("ck_notification_preferences_mode", $"mode IN ({EnumMemberValueConverter<NotificationDeliveryMode>.ToSqlInList()})");
        });

        builder.HasKey(x => new { x.UserId, x.Type, x.Channel });
        builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.Type)
            .HasColumnName("type")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<NotificationType>())
            .IsRequired();
        builder.Property(x => x.Channel)
            .HasColumnName("channel")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<NotificationChannelType>())
            .IsRequired();
        builder.Property(x => x.Mode)
            .HasColumnName("mode")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<NotificationDeliveryMode>())
            .HasDefaultValue(NotificationDeliveryMode.Immediate)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(u => u.NotificationPreferences)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
