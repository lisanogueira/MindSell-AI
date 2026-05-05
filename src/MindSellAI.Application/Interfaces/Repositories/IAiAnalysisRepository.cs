using MindSellAI.Application.DTOs.Dashboard;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Interfaces.Repositories;

public interface IAiAnalysisRepository
{
    Task<AiAnalysis?> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken);
    Task<AiAnalysis?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<RankedItemDto>> GetTopMainPainsAsync(int take, CancellationToken cancellationToken);
    Task<IReadOnlyList<RankedItemDto>> GetTopRecommendedProductsAsync(int take, CancellationToken cancellationToken);
    Task AddAsync(AiAnalysis analysis, CancellationToken cancellationToken);
}
