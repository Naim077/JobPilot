using JP.DataAccess.Converters;
using JP.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Profiles;

public sealed class ProfileConfiguration : IEntityTypeConfiguration<JP.Entities.Profiles.Profile>
{
    public void Configure(EntityTypeBuilder<JP.Entities.Profiles.Profile> builder)
    {
        builder.ToTable("profiles");

        builder.HasKey(x => x.UserId);
        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .ValueGeneratedNever();

        builder.Property(x => x.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(50);

        builder.Property(x => x.City)
            .HasColumnName("city")
            .HasMaxLength(120);

        builder.Property(x => x.Country)
            .HasColumnName("country")
            .HasMaxLength(120);

        builder.Property(x => x.Headline)
            .HasColumnName("headline")
            .HasMaxLength(300);

        builder.Property(x => x.Summary)
            .HasColumnName("summary")
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.Links).HasJsonColumn("links").IsRequired();

        builder.Property(x => x.WorkAuthorization)
            .HasColumnName("work_authorization")
            .HasMaxLength(200);

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("datetimeoffset")
            .HasDefaultValueSql("SYSDATETIMEOFFSET()")
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithOne(u => u.Profile)
            .HasForeignKey<JP.Entities.Profiles.Profile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
