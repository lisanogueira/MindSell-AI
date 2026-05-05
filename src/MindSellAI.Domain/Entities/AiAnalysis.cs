using MindSellAI.Domain.Common;

namespace MindSellAI.Domain.Entities;

public sealed class AiAnalysis : Entity
{
    public Guid LeadId { get; set; }
    public Lead Lead { get; set; } = default!;
    public Guid? QuizId { get; set; }
    public int InitialScore { get; set; }
    public string LeadProfile { get; set; } = string.Empty;
    public string MainPain { get; set; } = string.Empty;
    public string AwarenessLevel { get; set; } = string.Empty;
    public List<string> ProbableObjections { get; set; } = new();
    public string PersonalizedRecommendation { get; set; } = string.Empty;
    public string ShortSalesCopy { get; set; } = string.Empty;
    public string PersuasiveHeadline { get; set; } = string.Empty;
    public string FinalCta { get; set; } = string.Empty;
    public string RecommendedProduct { get; set; } = string.Empty;
    public string RawJson { get; set; } = string.Empty;
    public ProductOffer? ProductOffer { get; set; }
}
