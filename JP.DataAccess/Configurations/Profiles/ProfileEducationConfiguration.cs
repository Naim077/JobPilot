using JP.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Profiles;

public sealed class ProfileEducationConfiguration : IEntityTypeConfiguration<ProfileEducation>
{
    public void Configure(EntityTypeBuilder<ProfileEducation> builder)
    {
        builder.ToTable("profile_education");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Institution).HasColumnName("institution").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Degree).HasColumnName("degree").HasMaxLength(200).IsRequired();
        builder.Property(x => x.FieldOfStudy).HasColumnName("field_of_study").HasMaxLength(200);
        builder.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
        builder.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date");
        builder.Property(x => x.Grade).HasColumnName("grade").HasMaxLength(50);
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)");

        builder.HasIndex(x => x.UserId).HasDatabaseName("ix_profile_education_user_id");

        builder.HasOne(x => x.User)
            .WithMany(u => u.Educations)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
