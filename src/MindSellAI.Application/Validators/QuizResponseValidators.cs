using FluentValidation;
using MindSellAI.Application.DTOs.QuizResponses;

namespace MindSellAI.Application.Validators;

public sealed class SubmitQuizResponseRequestValidator : AbstractValidator<SubmitQuizResponseRequest>
{
    public SubmitQuizResponseRequestValidator()
    {
        RuleFor(x => x.LeadId).NotEmpty();
        RuleFor(x => x.QuizId).NotEmpty();
        RuleFor(x => x.Answers).NotEmpty();
        RuleFor(x => x.Answers)
            .Must(answers => answers.Select(x => x.QuestionId).Distinct().Count() == answers.Count)
            .WithMessage("Each question can be answered only once.");
        RuleForEach(x => x.Answers).SetValidator(new QuizAnswerRequestValidator());
    }
}

public sealed class QuizAnswerRequestValidator : AbstractValidator<QuizAnswerRequest>
{
    public QuizAnswerRequestValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();
        RuleFor(x => x.AnswerOptionId).NotEmpty();
    }
}
