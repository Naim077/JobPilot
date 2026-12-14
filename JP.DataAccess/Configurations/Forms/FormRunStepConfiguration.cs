using JP.Entities.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Forms;

public sealed class FormRunStepConfiguration : IEntityTypeConfiguration<FormRunStep>
{
    public void Configure(EntityTypeBuilder<FormRunStep> builder)
    {
        builder.ToTable("form_run_steps");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.FormRunId).HasColumnName("form_run_id").IsRequired();
        builder.Property(x => x.StepNo).HasColumnName("step_no").IsRequired();
        builder.Property(x => x.PageUrl).HasColumnName("page_url").HasMaxLength(2048).IsRequired();
        builder.ComplexCollection(x => x.Fields, b => b.ToJson("fields"));
        builder.Property(x => x.ScreenshotStorageKey).HasColumnName("screenshot_storage_key").HasMaxLength(512);
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Error).HasColumnName("error").HasColumnType("nvarchar(max)");

        builder.HasIndex(x => new { x.FormRunId, x.StepNo })
            .HasDatabaseName("uq_form_run_steps_form_run_id_step_no")
            .IsUnique();

        builder.HasOne(x => x.FormRun)
            .WithMany(r => r.Steps)
            .HasForeignKey(x => x.FormRunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
