using FluentValidation;
using MindSellAI.Application.DTOs.Leads;

namespace MindSellAI.Application.Validators;

public sealed class CreateLeadRequestValidator : AbstractValidator<CreateLeadRequest>
{
    public CreateLeadRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(180);
        RuleFor(x => x.Phone).MaximumLength(40);
        RuleFor(x => x.Source).MaximumLength(120);
    }
}
