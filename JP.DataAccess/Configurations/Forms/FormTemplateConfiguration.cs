using JP.Entities.Forms;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Forms;

public sealed class FormTemplateConfiguration : IEntityTypeConfiguration<FormTemplate>
{
    public void Configure(EntityTypeBuilder<FormTemplate> builder)
    {
        builder.ToTable("form_templates", t =>
        {
            t.HasCheckConstraint("ck_form_templates_platform", $"platform IN ({EnumMemberValueConverter<FormPlatform>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.Domain).HasColumnName("domain").HasMaxLength(255).IsRequired();
        builder.Property(x => x.Platform)
            .HasColumnName("platform")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<FormPlatform>())
            .IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1).IsRequired();
        builder.Property(x => x.Mapping).HasJsonColumn("mapping").IsRequired();
        builder.Property(x => x.IsEnabled).HasColumnName("is_enabled").HasDefaultValue(true).IsRequired();
        builder.Property(x => x.SuccessCount).HasColumnName("success_count").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.FailureCount).HasColumnName("failure_count").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.Domain, x.Version })
            .HasDatabaseName("uq_form_templates_domain_version")
            .IsUnique();
    }
}
