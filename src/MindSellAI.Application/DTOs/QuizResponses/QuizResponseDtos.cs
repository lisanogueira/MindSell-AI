namespace MindSellAI.Application.DTOs.QuizResponses;

public sealed record SubmitQuizResponseRequest(
    Guid LeadId,
    Guid QuizId,
    IReadOnlyList<QuizAnswerRequest> Answers);

public sealed record QuizAnswerRequest(Guid QuestionId, Guid AnswerOptionId);

public sealed record QuizResponseDto(
    Guid Id,
    Guid LeadId,
    Guid QuizId,
    Guid QuestionId,
    string QuestionText,
    Guid AnswerOptionId,
    string AnswerText,
    int Score,
    DateTimeOffset CreatedAt);

public sealed record QuizSubmissionResultDto(
    Guid LeadId,
    Guid QuizId,
    int InitialScore,
    string InitialSegment,
    IReadOnlyList<QuizResponseDto> Responses);
