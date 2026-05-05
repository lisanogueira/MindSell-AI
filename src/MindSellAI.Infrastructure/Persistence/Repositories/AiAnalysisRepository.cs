using Microsoft.EntityFrameworkCore;
using MindSellAI.Application.DTOs.Dashboard;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.Persistence.Repositories;

public sealed class AiAnalysisRepository : IAiAnalysisRepository
{
    private readonly AppDbContext _dbContext;

    public AiAnalysisRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<AiAnalysis?> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken)
    {
        return _dbContext.AiAnalyses
            .Include(x => x.ProductOffer)
            .FirstOrDefaultAsync(x => x.LeadId == leadId, cancellationToken);
    }

    public Task<AiAnalysis?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.AiAnalyses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<RankedItemDto>> GetTopMainPainsAsync(int take, CancellationToken cancellationToken)
    {
        return await _dbContext.AiAnalyses
            .AsNoTracking()
            .Where(x => x.MainPain != string.Empty)
            .GroupBy(x => x.MainPain)
            .Select(x => new RankedItemDto(x.Key, x.Count()))
            .OrderByDescending(x => x.Count)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RankedItemDto>> GetTopRecommendedProductsAsync(int take, CancellationToken cancellationToken)
    {
        return await _dbContext.AiAnalyses
            .AsNoTracking()
            .Where(x => x.RecommendedProduct != string.Empty)
            .GroupBy(x => x.RecommendedProduct)
            .Select(x => new RankedItemDto(x.Key, x.Count()))
            .OrderByDescending(x => x.Count)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(AiAnalysis analysis, CancellationToken cancellationToken)
    {
        return _dbContext.AiAnalyses.AddAsync(analysis, cancellationToken).AsTask();
    }
}
