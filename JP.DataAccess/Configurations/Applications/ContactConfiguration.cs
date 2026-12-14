using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Applications;

public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("contacts", t =>
        {
            t.HasCheckConstraint("ck_contacts_source", $"source IN ({EnumMemberValueConverter<ContactSource>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.CompanyId).HasColumnName("company_id").IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").HasColumnType("nvarchar(320)").HasMaxLength(320);
        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(50);
        builder.Property(x => x.JobTitle).HasColumnName("job_title").HasMaxLength(200);
        builder.Property(x => x.Source)
            .HasColumnName("source")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ContactSource>())
            .HasDefaultValue(ContactSource.Manual)
            .IsRequired();

        builder.HasIndex(x => new { x.UserId, x.Email })
            .HasDatabaseName("uq_contacts_user_id_email")
            .HasFilter("email IS NOT NULL")
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.Contacts)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Company)
            .WithMany(c => c.Contacts)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
