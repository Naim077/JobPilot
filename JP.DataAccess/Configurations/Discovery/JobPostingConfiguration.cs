using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Discovery;

public sealed class JobPostingConfiguration : IEntityTypeConfiguration<JobPosting>
{
    public void Configure(EntityTypeBuilder<JobPosting> builder)
    {
        builder.ToTable("job_postings", t =>
        {
            t.HasCheckConstraint("ck_job_postings_job_type", $"job_type IN ({EnumMemberValueConverter<JobType>.ToSqlInList()})");
            t.HasCheckConstraint("ck_job_postings_application_method", $"application_method IN ({EnumMemberValueConverter<JobApplicationMethod>.ToSqlInList()})");
            t.HasCheckConstraint("ck_job_postings_state", $"state IN ({EnumMemberValueConverter<JobPostingState>.ToSqlInList()})");
            t.HasCheckConstraint("ck_job_postings_match_score", "match_score IS NULL OR (match_score >= 0 AND match_score <= 100)");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.SourceId).HasColumnName("source_id");
        builder.Property(x => x.CompanyId).HasColumnName("company_id").IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
        builder.Property(x => x.Location).HasColumnName("location").HasMaxLength(200);
        builder.Property(x => x.IsRemote).HasColumnName("is_remote").HasDefaultValue(false).IsRequired();
        builder.Property(x => x.JobType)
            .HasColumnName("job_type")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<JobType>())
            .HasDefaultValue(JobType.Job)
            .IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.Url).HasColumnName("url").HasMaxLength(2048);
        builder.Property(x => x.ApplicationMethod)
            .HasColumnName("application_method")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<JobApplicationMethod>())
            .HasDefaultValue(JobApplicationMethod.Unknown)
            .IsRequired();
        builder.Property(x => x.ApplicationEmail).HasColumnName("application_email").HasColumnType("nvarchar(320)").HasMaxLength(320);
        builder.Property(x => x.ApplicationUrl).HasColumnName("application_url").HasMaxLength(2048);
        builder.Property(x => x.Deadline).HasColumnName("deadline").HasColumnType("date");
        builder.Property(x => x.PostedAt).HasColumnName("posted_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.State)
            .HasColumnName("state")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<JobPostingState>())
            .HasDefaultValue(JobPostingState.New)
            .IsRequired();
        builder.Property(x => x.MatchScore).HasColumnName("match_score").HasColumnType("smallint");
        builder.ComplexProperty(x => x.MatchExplanation, b => b.ToJson("match_explanation"));
        builder.Property(x => x.DedupeHash).HasColumnName("dedupe_hash").HasMaxLength(64).IsRequired();

        builder.Property(x => x.Raw).HasJsonColumn("raw");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.DedupeHash })
            .HasDatabaseName("uq_job_postings_user_id_dedupe_hash")
            .IsUnique();

        builder.HasIndex(x => new { x.UserId, x.State, x.MatchScore })
            .HasDatabaseName("ix_job_postings_user_id_state_match_score")
            .IsDescending(false, false, true);

        builder.HasIndex(x => x.Deadline)
            .HasDatabaseName("ix_job_postings_deadline");

        builder.HasOne(x => x.User)
            .WithMany(u => u.JobPostings)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Source)
            .WithMany(s => s.JobPostings)
            .HasForeignKey(x => x.SourceId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Company)
            .WithMany(c => c.JobPostings)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
