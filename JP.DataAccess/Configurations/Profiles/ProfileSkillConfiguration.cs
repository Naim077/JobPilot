using JP.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Profiles;

public sealed class ProfileSkillConfiguration : IEntityTypeConfiguration<ProfileSkill>
{
    public void Configure(EntityTypeBuilder<ProfileSkill> builder)
    {
        builder.ToTable("profile_skills");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(100);
        builder.Property(x => x.Level).HasColumnName("level").HasColumnType("smallint");

        // PostgreSQL expression unique index: UQ (user_id, lower(name))
        // Note: In PostgreSQL migrations, ensure expression SQL uses: CREATE UNIQUE INDEX ux_profile_skills_user_id_lower_name ON profile_skills (user_id, lower(name));
        builder.HasIndex(x => new { x.UserId, x.Name })
            .HasDatabaseName("ux_profile_skills_user_id_lower_name")
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.Skills)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
