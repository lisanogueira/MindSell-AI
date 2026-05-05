using FluentValidation;
using MindSellAI.Application.DTOs.Quizzes;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Application.Validators;

public sealed class CreateQuizRequestValidator : AbstractValidator<CreateQuizRequest>
{
    public CreateQuizRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Slug)
            .MaximumLength(180)
            .Matches("^[a-z0-9-]+$")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug))
            .WithMessage("Slug must contain only lowercase letters, numbers and hyphens.");

        RuleFor(x => x.Questions).NotEmpty();
        RuleForEach(x => x.Questions).SetValidator(new CreateQuestionRequestValidator());
    }
}

public sealed class CreateQuestionRequestValidator : AbstractValidator<CreateQuestionRequest>
{
    public CreateQuestionRequestValidator()
    {
        RuleFor(x => x.Text).NotEmpty().MaximumLength(500);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Type).Equal(QuestionType.SingleChoice);
        RuleFor(x => x.AnswerOptions).NotEmpty().Must(x => x.Count >= 2)
            .WithMessage("Each question must have at least two answer options.");
        RuleForEach(x => x.AnswerOptions).SetValidator(new CreateAnswerOptionRequestValidator());
    }
}

public sealed class CreateAnswerOptionRequestValidator : AbstractValidator<CreateAnswerOptionRequest>
{
    public CreateAnswerOptionRequestValidator()
    {
        RuleFor(x => x.Text).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Score).InclusiveBetween(0, 100);
        RuleFor(x => x.EmotionalTag).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}
