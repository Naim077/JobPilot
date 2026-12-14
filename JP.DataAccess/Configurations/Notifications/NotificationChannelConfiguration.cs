using JP.Entities.Notifications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Notifications;

public sealed class NotificationChannelConfiguration : IEntityTypeConfiguration<NotificationChannel>
{
    public void Configure(EntityTypeBuilder<NotificationChannel> builder)
    {
        builder.ToTable("notification_channels", t =>
        {
            t.HasCheckConstraint("ck_notification_channels_channel", $"channel IN ({EnumMemberValueConverter<NotificationChannelType>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Channel)
            .HasColumnName("channel")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<NotificationChannelType>())
            .IsRequired();
        builder.Property(x => x.EndpointEnc).HasColumnName("endpoint_enc").HasColumnType("varbinary(max)");
        builder.Property(x => x.IsEnabled).HasColumnName("is_enabled").HasDefaultValue(true).IsRequired();
        builder.Property(x => x.VerifiedAt).HasColumnName("verified_at").HasColumnType("datetimeoffset");

        builder.HasIndex(x => new { x.UserId, x.Channel })
            .HasDatabaseName("uq_notification_channels_user_id_channel")
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.NotificationChannels)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
