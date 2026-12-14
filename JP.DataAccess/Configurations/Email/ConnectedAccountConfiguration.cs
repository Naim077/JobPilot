using JP.Entities.Email;
using JP.Entities.Enums;
using JP.DataAccess.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Email;

public sealed class ConnectedAccountConfiguration : IEntityTypeConfiguration<ConnectedAccount>
{
    public void Configure(EntityTypeBuilder<ConnectedAccount> builder)
    {
        builder.ToTable("connected_accounts", t =>
        {
            t.HasCheckConstraint("ck_connected_accounts_provider", $"provider IN ({EnumMemberValueConverter<EmailProvider>.ToSqlInList()})");
            t.HasCheckConstraint("ck_connected_accounts_status", $"status IN ({EnumMemberValueConverter<ConnectedAccountStatus>.ToSqlInList()})");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.Provider)
            .HasColumnName("provider")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<EmailProvider>())
            .IsRequired();
        builder.Property(x => x.ProviderAccountId).HasColumnName("provider_account_id").HasMaxLength(255).IsRequired();
        builder.Property(x => x.EmailAddress).HasColumnName("email_address").HasMaxLength(320).IsRequired();
        builder.Property(x => x.Scopes).HasColumnName("scopes").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.AccessTokenEnc).HasColumnName("access_token_enc").HasColumnType("varbinary(max)").IsRequired();
        builder.Property(x => x.RefreshTokenEnc).HasColumnName("refresh_token_enc").HasColumnType("varbinary(max)");
        builder.Property(x => x.TokenExpiresAt).HasColumnName("token_expires_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("nvarchar(64)")
            .HasConversion(new EnumMemberValueConverter<ConnectedAccountStatus>())
            .HasDefaultValue(ConnectedAccountStatus.Active)
            .IsRequired();
        builder.Property(x => x.SyncCursor).HasColumnName("sync_cursor").HasMaxLength(255);
        builder.Property(x => x.WatchExpiresAt).HasColumnName("watch_expires_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.LastSyncAt).HasColumnName("last_sync_at").HasColumnType("datetimeoffset");
        builder.Property(x => x.LastError).HasColumnName("last_error").HasColumnType("nvarchar(max)");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.Provider, x.ProviderAccountId })
            .HasDatabaseName("uq_connected_accounts_user_provider_account")
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.ConnectedAccounts)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
