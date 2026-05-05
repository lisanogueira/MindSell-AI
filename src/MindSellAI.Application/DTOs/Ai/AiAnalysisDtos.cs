namespace MindSellAI.Application.DTOs.Ai;

public sealed record AiAnalysisDto(
    Guid Id,
    Guid LeadId,
    Guid? QuizId,
    int InitialScore,
    string LeadProfile,
    string MainPain,
    string AwarenessLevel,
    IReadOnlyList<string> ProbableObjections,
    string PersonalizedRecommendation,
    string ShortSalesCopy,
    string PersuasiveHeadline,
    string FinalCta,
    string RecommendedProduct,
    DateTimeOffset CreatedAt);
