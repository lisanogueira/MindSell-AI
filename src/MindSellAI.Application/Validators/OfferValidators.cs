using FluentValidation;
using MindSellAI.Application.DTOs.Offers;

namespace MindSellAI.Application.Validators;

public sealed class CreateOfferRequestValidator : AbstractValidator<CreateOfferRequest>
{
    public CreateOfferRequestValidator()
    {
        RuleFor(x => x.LeadId).NotEmpty();
        RuleFor(x => x.AiAnalysisId).NotEmpty();
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1200);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DiscountPercentage).InclusiveBetween(0, 100);
        RuleFor(x => x.Bonus).NotNull().MaximumLength(800);
        RuleFor(x => x.SalesCopy).NotEmpty().MaximumLength(2500);
        RuleFor(x => x.FinalCta).NotEmpty().MaximumLength(300);
    }
}
