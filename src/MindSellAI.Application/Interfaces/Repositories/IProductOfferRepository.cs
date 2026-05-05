using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Interfaces.Repositories;

public interface IProductOfferRepository
{
    Task<ProductOffer?> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken);
    Task<ProductOffer?> GetByAnalysisIdAsync(Guid aiAnalysisId, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
    Task<int> CountConvertedAsync(CancellationToken cancellationToken);
    Task AddAsync(ProductOffer offer, CancellationToken cancellationToken);
}
