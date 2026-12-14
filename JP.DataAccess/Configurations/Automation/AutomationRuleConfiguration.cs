using JP.Entities.Automation;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Automation;

public sealed class AutomationRuleConfiguration : IEntityTypeConfiguration<AutomationRule>
{
    public void Configure(EntityTypeBuilder<AutomationRule> builder)
    {
        builder.ToTable("automation_rules", t =>
        {
            t.HasCheckConstraint("ck_automation_rules_mode", $"mode IN ({EnumMemberValueConverter<AutomationMode>.ToSqlInList()})");
            t.HasCheckConstraint("ck_automation_rules_min_match_score", "min_match_score IS NULL OR (min_match_score >= 0 AND min_match_score <= 100)");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        builder.Property(x => x.Mode)
            .HasColumnName("mode")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<AutomationMode>())
            .HasDefaultValue(AutomationMode.Review)
            .IsRequired();
        builder.ComplexProperty(x => x.Conditions, b => b.ToJson("conditions"));
        builder.Property(x => x.MinMatchScore).HasColumnName("min_match_score").HasColumnType("smallint");
        builder.Property(x => x.AllowedMethods).HasColumnName("allowed_methods").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.DailyCap).HasColumnName("daily_cap");
        builder.Property(x => x.DefaultCvDocumentId).HasColumnName("default_cv_document_id");
        builder.Property(x => x.TemplateKey).HasColumnName("template_key").HasMaxLength(100);

        // SQL Server rowversion optimistic concurrency token
        builder.Property(x => x.Version)
            .HasColumnName("row_version")
            .IsRowVersion();

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.IsActive })
            .HasDatabaseName("ix_automation_rules_user_id_is_active");

        builder.HasOne(x => x.User)
            .WithMany(u => u.AutomationRules)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.DefaultCvDocument)
            .WithMany()
            .HasForeignKey(x => x.DefaultCvDocumentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
