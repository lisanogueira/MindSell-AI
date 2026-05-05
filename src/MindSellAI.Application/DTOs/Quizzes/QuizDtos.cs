using MindSellAI.Domain.Enums;

namespace MindSellAI.Application.DTOs.Quizzes;

public sealed record CreateQuizRequest(
    string Title,
    string? Slug,
    string Description,
    IReadOnlyList<CreateQuestionRequest> Questions);

public sealed record CreateQuestionRequest(
    string Text,
    int SortOrder,
    QuestionType Type,
    IReadOnlyList<CreateAnswerOptionRequest> AnswerOptions);

public sealed record CreateAnswerOptionRequest(
    string Text,
    int Score,
    string EmotionalTag,
    int SortOrder);

public sealed record QuizDto(
    Guid Id,
    string Title,
    string Slug,
    string Description,
    bool IsActive,
    IReadOnlyList<QuestionDto> Questions);

public sealed record QuestionDto(
    Guid Id,
    string Text,
    int SortOrder,
    QuestionType Type,
    IReadOnlyList<AnswerOptionDto> AnswerOptions);

public sealed record AnswerOptionDto(
    Guid Id,
    string Text,
    int Score,
    string EmotionalTag,
    int SortOrder);
