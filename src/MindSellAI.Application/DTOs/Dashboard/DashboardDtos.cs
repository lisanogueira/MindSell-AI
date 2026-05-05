namespace MindSellAI.Application.DTOs.Dashboard;

public sealed record RankedItemDto(string Name, int Count);

public sealed record DashboardSummaryDto(
    int TotalLeads,
    int QuizzesAnswered,
    IReadOnlyList<RankedItemDto> MainPains,
    IReadOnlyList<RankedItemDto> RecommendedProducts,
    decimal SimulatedConversionRate);
