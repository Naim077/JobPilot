using JP.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JP.DataAccess.Configurations.Profiles;

public sealed class AnswerBankItemConfiguration : IEntityTypeConfiguration<AnswerBankItem>
{
    public void Configure(EntityTypeBuilder<AnswerBankItem> builder)
    {
        builder.ToTable("answer_bank");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(x => x.QuestionKey).HasColumnName("question_key").HasMaxLength(150).IsRequired();
        builder.Property(x => x.QuestionText).HasColumnName("question_text").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.AnswerText).HasColumnName("answer_text").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.Category).HasColumnName("category").HasMaxLength(100);
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetimeoffset").HasDefaultValueSql("SYSDATETIMEOFFSET()").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.QuestionKey })
            .HasDatabaseName("uq_answer_bank_user_id_question_key")
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.AnswerBankItems)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
