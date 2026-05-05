using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.Persistence.Configurations;

public sealed class AiAnalysisConfiguration : IEntityTypeConfiguration<AiAnalysis>
{
    public void Configure(EntityTypeBuilder<AiAnalysis> builder)
    {
        builder.ToTable("ai_analyses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.LeadProfile).IsRequired().HasMaxLength(800);
        builder.Property(x => x.MainPain).IsRequired().HasMaxLength(250);
        builder.Property(x => x.AwarenessLevel).IsRequired().HasMaxLength(120);
        builder.Property(x => x.PersonalizedRecommendation).IsRequired().HasMaxLength(1800);
        builder.Property(x => x.ShortSalesCopy).IsRequired().HasMaxLength(2500);
        builder.Property(x => x.PersuasiveHeadline).IsRequired().HasMaxLength(250);
        builder.Property(x => x.FinalCta).IsRequired().HasMaxLength(300);
        builder.Property(x => x.RecommendedProduct).IsRequired().HasMaxLength(180);
        builder.Property(x => x.RawJson).IsRequired().HasColumnType("jsonb");
        builder.Property(x => x.ProbableObjections)
            .HasConversion(
                value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                value => JsonSerializer.Deserialize<List<string>>(value, (JsonSerializerOptions?)null) ?? new List<string>())
            .HasColumnType("jsonb");

        builder.HasOne(x => x.Lead)
            .WithOne(x => x.AiAnalysis)
            .HasForeignKey<AiAnalysis>(x => x.LeadId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.LeadId).IsUnique();
    }
}
