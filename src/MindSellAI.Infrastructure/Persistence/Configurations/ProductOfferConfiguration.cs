using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.Persistence.Configurations;

public sealed class ProductOfferConfiguration : IEntityTypeConfiguration<ProductOffer>
{
    public void Configure(EntityTypeBuilder<ProductOffer> builder)
    {
        builder.ToTable("product_offers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ProductName).IsRequired().HasMaxLength(180);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(1200);
        builder.Property(x => x.Price).HasPrecision(10, 2);
        builder.Property(x => x.DiscountPercentage).HasPrecision(5, 2);
        builder.Property(x => x.Bonus).HasMaxLength(800);
        builder.Property(x => x.SalesCopy).IsRequired().HasMaxLength(2500);
        builder.Property(x => x.FinalCta).IsRequired().HasMaxLength(300);
        builder.Property(x => x.ConversionStatus).HasConversion<string>().IsRequired().HasMaxLength(32);

        builder.HasOne(x => x.Lead)
            .WithMany()
            .HasForeignKey(x => x.LeadId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AiAnalysis)
            .WithOne(x => x.ProductOffer)
            .HasForeignKey<ProductOffer>(x => x.AiAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.LeadId).IsUnique();
        builder.HasIndex(x => x.AiAnalysisId).IsUnique();
    }
}
