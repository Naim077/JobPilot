using JP.Entities.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Email;

public sealed class EmailThreadConfiguration : IEntityTypeConfiguration<EmailThread>
{
    public void Configure(EntityTypeBuilder<EmailThread> builder)
    {
        builder.ToTable("email_threads");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.ConnectedAccountId).HasColumnName("connected_account_id").IsRequired();
        builder.Property(x => x.ProviderThreadId).HasColumnName("provider_thread_id").HasMaxLength(255).IsRequired();
        builder.Property(x => x.ApplicationId).HasColumnName("application_id");
        builder.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(1000);
        builder.Property(x => x.LastMessageAt).HasColumnName("last_message_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.ConnectedAccountId, x.ProviderThreadId })
            .HasDatabaseName("uq_email_threads_account_provider_thread")
            .IsUnique();

        builder.HasIndex(x => x.ApplicationId)
            .HasDatabaseName("ix_email_threads_application_id");

        builder.HasOne(x => x.User)
            .WithMany(u => u.EmailThreads)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.ConnectedAccount)
            .WithMany(a => a.EmailThreads)
            .HasForeignKey(x => x.ConnectedAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Application)
            .WithMany(a => a.EmailThreads)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
