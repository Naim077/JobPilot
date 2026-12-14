using JP.Entities.Operations;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Operations;

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_log", t =>
        {
            t.HasCheckConstraint("ck_audit_log_actor", $"actor IN ({EnumMemberValueConverter<AuditActor>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("bigint")
            .UseIdentityColumn();

        builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.Actor)
            .HasColumnName("actor")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<AuditActor>())
            .IsRequired();
        builder.Property(x => x.Action).HasColumnName("action").HasMaxLength(150).IsRequired();
        builder.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(100).IsRequired();
        builder.Property(x => x.EntityId).HasColumnName("entity_id").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Payload).HasJsonColumn("payload");
        builder.Property(x => x.Ip).HasColumnName("ip").HasColumnType("nvarchar(45)");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.CreatedAt })
            .HasDatabaseName("ix_audit_log_user_id_created_at")
            .IsDescending(false, true);

        builder.HasIndex(x => new { x.EntityType, x.EntityId })
            .HasDatabaseName("ix_audit_log_entity_type_entity_id");

        // No cascade on user deletion: user_id is set to NULL so security history survives anonymized
        builder.HasOne(x => x.User)
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
