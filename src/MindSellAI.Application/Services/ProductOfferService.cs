using MindSellAI.Application.Common.Exceptions;
using MindSellAI.Application.DTOs.Offers;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Services;

public sealed class ProductOfferService : IProductOfferService
{
    private readonly ILeadRepository _leads;
    private readonly IAiAnalysisRepository _analyses;
    private readonly IProductOfferRepository _offers;
    private readonly IUnitOfWork _unitOfWork;

    public ProductOfferService(
        ILeadRepository leads,
        IAiAnalysisRepository analyses,
        IProductOfferRepository offers,
        IUnitOfWork unitOfWork)
    {
        _leads = leads;
        _analyses = analyses;
        _offers = offers;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductOfferDto> CreateAsync(CreateOfferRequest request, CancellationToken cancellationToken)
    {
        _ = await _leads.GetByIdAsync(request.LeadId, cancellationToken)
            ?? throw new NotFoundException("Lead", request.LeadId);

        var analysis = await _analyses.GetByIdAsync(request.AiAnalysisId, cancellationToken)
            ?? throw new NotFoundException("AI analysis", request.AiAnalysisId);

        if (analysis.LeadId != request.LeadId)
        {
            throw new ConflictException("This AI analysis does not belong to the provided lead.");
        }

        var existingForLead = await _offers.GetByLeadIdAsync(request.LeadId, cancellationToken);
        if (existingForLead is not null)
        {
            throw new ConflictException("This lead already has a product offer.");
        }

        var existing = await _offers.GetByAnalysisIdAsync(request.AiAnalysisId, cancellationToken);
        if (existing is not null)
        {
            throw new ConflictException("This AI analysis already has a product offer.");
        }

        var offer = new ProductOffer
        {
            LeadId = request.LeadId,
            AiAnalysisId = request.AiAnalysisId,
            ProductName = request.ProductName.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            DiscountPercentage = request.DiscountPercentage,
            Bonus = request.Bonus?.Trim() ?? string.Empty,
            SalesCopy = request.SalesCopy.Trim(),
            FinalCta = request.FinalCta.Trim()
        };

        await _offers.AddAsync(offer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(offer);
    }

    public async Task<ProductOfferDto> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken)
    {
        var offer = await _offers.GetByLeadIdAsync(leadId, cancellationToken)
            ?? throw new NotFoundException("Product offer for lead", leadId);

        return ToDto(offer);
    }

    private static ProductOfferDto ToDto(ProductOffer offer)
    {
        return new ProductOfferDto(
            offer.Id,
            offer.LeadId,
            offer.AiAnalysisId,
            offer.ProductName,
            offer.Description,
            offer.Price,
            offer.DiscountPercentage,
            offer.Bonus,
            offer.SalesCopy,
            offer.FinalCta,
            offer.ConversionStatus,
            offer.CreatedAt,
            offer.ConvertedAt);
    }
}
