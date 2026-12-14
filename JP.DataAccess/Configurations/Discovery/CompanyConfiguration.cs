using JP.Entities.Discovery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Discovery;

public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("companies");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(250).IsRequired();
        builder.Property(x => x.NormalizedName).HasColumnName("normalized_name").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Domain).HasColumnName("domain").HasMaxLength(255);
        builder.Property(x => x.Website).HasColumnName("website").HasMaxLength(2048);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => x.NormalizedName)
            .HasDatabaseName("uq_companies_normalized_name")
            .IsUnique();

        builder.HasIndex(x => x.Domain)
            .HasDatabaseName("ix_companies_domain");
    }
}
