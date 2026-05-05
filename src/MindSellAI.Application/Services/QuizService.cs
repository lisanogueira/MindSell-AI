using System.Text.RegularExpressions;
using MindSellAI.Application.Common.Exceptions;
using MindSellAI.Application.DTOs.Quizzes;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Services;

public sealed partial class QuizService : IQuizService
{
    private readonly IQuizRepository _quizzes;
    private readonly IUnitOfWork _unitOfWork;

    public QuizService(IQuizRepository quizzes, IUnitOfWork unitOfWork)
    {
        _quizzes = quizzes;
        _unitOfWork = unitOfWork;
    }

    public async Task<QuizDto> CreateAsync(CreateQuizRequest request, CancellationToken cancellationToken)
    {
        var slug = string.IsNullOrWhiteSpace(request.Slug) ? Slugify(request.Title) : request.Slug.Trim();
        var existing = await _quizzes.GetBySlugAsync(slug, cancellationToken);
        if (existing is not null)
        {
            throw new ConflictException("A quiz with this slug already exists.");
        }

        var quiz = new Quiz
        {
            Title = request.Title.Trim(),
            Slug = slug,
            Description = request.Description.Trim(),
            Questions = request.Questions
                .OrderBy(x => x.SortOrder)
                .Select(question => new Question
                {
                    Text = question.Text.Trim(),
                    SortOrder = question.SortOrder,
                    Type = question.Type,
                    AnswerOptions = question.AnswerOptions
                        .OrderBy(x => x.SortOrder)
                        .Select(option => new AnswerOption
                        {
                            Text = option.Text.Trim(),
                            Score = option.Score,
                            EmotionalTag = option.EmotionalTag.Trim(),
                            SortOrder = option.SortOrder
                        })
                        .ToList()
                })
                .ToList()
        };

        await _quizzes.AddAsync(quiz, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(quiz);
    }

    public async Task<IReadOnlyList<QuizDto>> ListAsync(CancellationToken cancellationToken)
    {
        var quizzes = await _quizzes.ListAsync(cancellationToken);
        return quizzes.Select(ToDto).ToList();
    }

    public async Task<QuizDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var quiz = await _quizzes.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Quiz", id);

        return ToDto(quiz);
    }

    private static QuizDto ToDto(Quiz quiz)
    {
        return new QuizDto(
            quiz.Id,
            quiz.Title,
            quiz.Slug,
            quiz.Description,
            quiz.IsActive,
            quiz.Questions
                .OrderBy(x => x.SortOrder)
                .Select(question => new QuestionDto(
                    question.Id,
                    question.Text,
                    question.SortOrder,
                    question.Type,
                    question.AnswerOptions
                        .OrderBy(x => x.SortOrder)
                        .Select(option => new AnswerOptionDto(
                            option.Id,
                            option.Text,
                            option.Score,
                            option.EmotionalTag,
                            option.SortOrder))
                        .ToList()))
                .ToList());
    }

    private static string Slugify(string value)
    {
        var slug = SlugInvalidCharactersRegex().Replace(value.Trim().ToLowerInvariant(), "-");
        slug = MultiHyphenRegex().Replace(slug, "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? $"quiz-{Guid.NewGuid():N}" : slug;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex SlugInvalidCharactersRegex();

    [GeneratedRegex("-+")]
    private static partial Regex MultiHyphenRegex();
}
