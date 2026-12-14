using JP.Entities.Profiles;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Profiles;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents", t =>
        {
            t.HasCheckConstraint("ck_documents_kind", $"kind IN ({EnumMemberValueConverter<DocumentKind>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<DocumentKind>())
            .IsRequired();
        builder.Property(x => x.Label).HasColumnName("label").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Tags).HasColumnName("tags").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.FileName).HasColumnName("file_name").HasMaxLength(255).IsRequired();
        builder.Property(x => x.ContentType).HasColumnName("content_type").HasMaxLength(150).IsRequired();
        builder.Property(x => x.SizeBytes).HasColumnName("size_bytes").HasColumnType("bigint").IsRequired();
        builder.Property(x => x.Sha256).HasColumnName("sha256").HasMaxLength(64).IsRequired();
        builder.Property(x => x.StorageKey).HasColumnName("storage_key").HasMaxLength(512).IsRequired();
        builder.Property(x => x.IsDefault).HasColumnName("is_default").HasDefaultValue(false).IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();
        builder.Property(x => x.DeletedAt).HasColumnName("deleted_at").HasColumnType("datetimeoffset");

        // Partial unique index: at most one active default document per (user_id, kind)
        builder.HasIndex(x => new { x.UserId, x.Kind })
            .HasDatabaseName("uq_documents_user_id_kind_default")
            .HasFilter("is_default = 1 AND deleted_at IS NULL")
            .IsUnique();

        builder.HasIndex(x => new { x.UserId, x.Kind })
            .HasDatabaseName("ix_documents_user_id_kind");

        builder.HasOne(x => x.User)
            .WithMany(u => u.Documents)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
