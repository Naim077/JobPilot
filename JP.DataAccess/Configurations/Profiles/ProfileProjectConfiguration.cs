using JP.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Profiles;

public sealed class ProfileProjectConfiguration : IEntityTypeConfiguration<ProfileProject>
{
    public void Configure(EntityTypeBuilder<ProfileProject> builder)
    {
        builder.ToTable("profile_projects");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Url).HasColumnName("url").HasMaxLength(2048);
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
        builder.Property(x => x.Technologies).HasColumnName("technologies").HasColumnType("nvarchar(max)").IsRequired();

        builder.HasIndex(x => x.UserId).HasDatabaseName("ix_profile_projects_user_id");

        builder.HasOne(x => x.User)
            .WithMany(u => u.Projects)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
