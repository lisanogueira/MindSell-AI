using MindSellAI.Domain.Common;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Domain.Entities;

public sealed class ProductOffer : Entity
{
    public Guid LeadId { get; set; }
    public Lead Lead { get; set; } = default!;
    public Guid AiAnalysisId { get; set; }
    public AiAnalysis AiAnalysis { get; set; } = default!;
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal DiscountPercentage { get; set; }
    public string Bonus { get; set; } = string.Empty;
    public string SalesCopy { get; set; } = string.Empty;
    public string FinalCta { get; set; } = string.Empty;
    public ConversionStatus ConversionStatus { get; set; } = ConversionStatus.Simulated;
    public DateTimeOffset? ConvertedAt { get; set; }
}
