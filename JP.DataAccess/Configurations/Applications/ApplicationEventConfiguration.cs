using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Applications;

public sealed class ApplicationEventConfiguration : IEntityTypeConfiguration<ApplicationEvent>
{
    public void Configure(EntityTypeBuilder<ApplicationEvent> builder)
    {
        builder.ToTable("application_events", t =>
        {
            t.HasCheckConstraint("ck_application_events_actor", $"actor IN ({EnumMemberValueConverter<EventActor>.ToSqlInList()})");
            t.HasCheckConstraint("ck_application_events_from_status", $"from_status IS NULL OR from_status IN ({EnumMemberValueConverter<ApplicationStatus>.ToSqlInList()})");
            t.HasCheckConstraint("ck_application_events_to_status", $"to_status IS NULL OR to_status IN ({EnumMemberValueConverter<ApplicationStatus>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ApplicationId).HasColumnName("application_id").IsRequired();
        builder.Property(x => x.Type).HasColumnName("type").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Actor)
            .HasColumnName("actor")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<EventActor>())
            .IsRequired();
        builder.Property(x => x.FromStatus)
            .HasColumnName("from_status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ApplicationStatus>());
        builder.Property(x => x.ToStatus)
            .HasColumnName("to_status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ApplicationStatus>());
        builder.Property(x => x.Payload).HasJsonColumn("payload");
        builder.Property(x => x.OccurredAt).HasColumnName("occurred_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.ApplicationId, x.OccurredAt })
            .HasDatabaseName("ix_application_events_application_id_occurred_at");

        builder.HasOne(x => x.User)
            .WithMany(u => u.ApplicationEvents)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.Events)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
