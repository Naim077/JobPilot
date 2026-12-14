using JP.Entities.Discovery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Discovery;

public sealed class CompanyBlocklistEntryConfiguration : IEntityTypeConfiguration<CompanyBlocklistEntry>
{
    public void Configure(EntityTypeBuilder<CompanyBlocklistEntry> builder)
    {
        builder.ToTable("company_blocklist");

        builder.HasKey(x => new { x.UserId, x.CompanyId });
        builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.CompanyId).HasColumnName("company_id");
        builder.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(500);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(u => u.BlockedCompanies)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Company)
            .WithMany(c => c.BlockedByUsers)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
