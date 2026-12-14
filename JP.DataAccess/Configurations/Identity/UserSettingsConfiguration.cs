using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Identity;

public sealed class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    public void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        builder.ToTable("user_settings", t =>
        {
            t.HasCheckConstraint("ck_user_settings_default_mode", $"default_mode IN ({EnumMemberValueConverter<AutomationMode>.ToSqlInList()})");
            t.HasCheckConstraint("ck_user_settings_digest_frequency", $"digest_frequency IN ({EnumMemberValueConverter<DigestFrequency>.ToSqlInList()})");
        });

        builder.HasKey(x => x.UserId);
        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .ValueGeneratedNever();

        builder.Property(x => x.AutomationPaused)
            .HasColumnName("automation_paused")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.DefaultMode)
            .HasColumnName("default_mode")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<AutomationMode>())
            .HasDefaultValue(AutomationMode.Review)
            .IsRequired();

        builder.Property(x => x.DailyEmailCap)
            .HasColumnName("daily_email_cap")
            .HasDefaultValue(20)
            .IsRequired();

        builder.Property(x => x.MinSendGapSeconds)
            .HasColumnName("min_send_gap_seconds")
            .HasDefaultValue(120)
            .IsRequired();

        builder.Property(x => x.QuietHoursStart)
            .HasColumnName("quiet_hours_start")
            .HasColumnType("time");

        builder.Property(x => x.QuietHoursEnd)
            .HasColumnName("quiet_hours_end")
            .HasColumnType("time");

        builder.Property(x => x.DigestFrequency)
            .HasColumnName("digest_frequency")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<DigestFrequency>())
            .HasDefaultValue(DigestFrequency.Daily)
            .IsRequired();

        builder.Property(x => x.SnippetRetentionDays)
            .HasColumnName("snippet_retention_days")
            .HasDefaultValue(90)
            .IsRequired();

        builder.Property(x => x.StoreFullBodies)
            .HasColumnName("store_full_bodies")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("datetimeoffset")
            .HasDefaultValueSql("SYSDATETIMEOFFSET()")
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithOne(u => u.Settings)
            .HasForeignKey<UserSettings>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
