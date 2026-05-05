using MindSellAI.Domain.Enums;

namespace MindSellAI.Application.DTOs.Offers;

public sealed record CreateOfferRequest(
    Guid LeadId,
    Guid AiAnalysisId,
    string ProductName,
    string Description,
    decimal Price,
    decimal DiscountPercentage,
    string Bonus,
    string SalesCopy,
    string FinalCta);

public sealed record ProductOfferDto(
    Guid Id,
    Guid LeadId,
    Guid AiAnalysisId,
    string ProductName,
    string Description,
    decimal Price,
    decimal DiscountPercentage,
    string Bonus,
    string SalesCopy,
    string FinalCta,
    ConversionStatus ConversionStatus,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ConvertedAt);
