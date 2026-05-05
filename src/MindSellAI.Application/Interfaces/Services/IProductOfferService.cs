using MindSellAI.Application.DTOs.Offers;

namespace MindSellAI.Application.Interfaces.Services;

public interface IProductOfferService
{
    Task<ProductOfferDto> CreateAsync(CreateOfferRequest request, CancellationToken cancellationToken);
    Task<ProductOfferDto> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken);
}
