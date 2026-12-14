using JP.Entities.Discovery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Discovery;

public sealed class SearchProfileConfiguration : IEntityTypeConfiguration<SearchProfile>
{
    public void Configure(EntityTypeBuilder<SearchProfile> builder)
    {
        builder.ToTable("search_profiles");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Keywords).HasColumnName("keywords").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.JobTypes).HasColumnName("job_types").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.Locations).HasColumnName("locations").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.RemoteOnly).HasColumnName("remote_only").HasDefaultValue(false).IsRequired();
        builder.Property(x => x.MinExperienceYears).HasColumnName("min_experience_years");
        builder.Property(x => x.MaxExperienceYears).HasColumnName("max_experience_years");
        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.IsActive })
            .HasDatabaseName("ix_search_profiles_user_id_is_active");

        builder.HasOne(x => x.User)
            .WithMany(u => u.SearchProfiles)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
