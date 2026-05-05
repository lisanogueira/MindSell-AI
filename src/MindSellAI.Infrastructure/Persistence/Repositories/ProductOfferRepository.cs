using Microsoft.EntityFrameworkCore;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Domain.Entities;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Infrastructure.Persistence.Repositories;

public sealed class ProductOfferRepository : IProductOfferRepository
{
    private readonly AppDbContext _dbContext;

    public ProductOfferRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ProductOffer?> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken)
    {
        return _dbContext.ProductOffers.FirstOrDefaultAsync(x => x.LeadId == leadId, cancellationToken);
    }

    public Task<ProductOffer?> GetByAnalysisIdAsync(Guid aiAnalysisId, CancellationToken cancellationToken)
    {
        return _dbContext.ProductOffers.FirstOrDefaultAsync(x => x.AiAnalysisId == aiAnalysisId, cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return _dbContext.ProductOffers.CountAsync(cancellationToken);
    }

    public Task<int> CountConvertedAsync(CancellationToken cancellationToken)
    {
        return _dbContext.ProductOffers.CountAsync(x => x.ConversionStatus == ConversionStatus.Converted, cancellationToken);
    }

    public Task AddAsync(ProductOffer offer, CancellationToken cancellationToken)
    {
        return _dbContext.ProductOffers.AddAsync(offer, cancellationToken).AsTask();
    }
}
