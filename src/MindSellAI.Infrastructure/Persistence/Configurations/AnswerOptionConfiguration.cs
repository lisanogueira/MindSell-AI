using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.Persistence.Configurations;

public sealed class AnswerOptionConfiguration : IEntityTypeConfiguration<AnswerOption>
{
    public void Configure(EntityTypeBuilder<AnswerOption> builder)
    {
        builder.ToTable("answer_options");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Text).IsRequired().HasMaxLength(300);
        builder.Property(x => x.EmotionalTag).IsRequired().HasMaxLength(80);
        builder.HasIndex(x => new { x.QuestionId, x.SortOrder });
    }
}
