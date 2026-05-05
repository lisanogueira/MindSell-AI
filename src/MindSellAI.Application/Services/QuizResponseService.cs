using FluentValidation;
using MindSellAI.Application.Common.Exceptions;
using MindSellAI.Application.DTOs.QuizResponses;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Services;

public sealed class QuizResponseService : IQuizResponseService
{
    private readonly ILeadRepository _leads;
    private readonly IQuizRepository _quizzes;
    private readonly IQuizResponseRepository _responses;
    private readonly IUnitOfWork _unitOfWork;

    public QuizResponseService(
        ILeadRepository leads,
        IQuizRepository quizzes,
        IQuizResponseRepository responses,
        IUnitOfWork unitOfWork)
    {
        _leads = leads;
        _quizzes = quizzes;
        _responses = responses;
        _unitOfWork = unitOfWork;
    }

    public async Task<QuizSubmissionResultDto> SubmitAsync(SubmitQuizResponseRequest request, CancellationToken cancellationToken)
    {
        _ = await _leads.GetByIdAsync(request.LeadId, cancellationToken)
            ?? throw new NotFoundException("Lead", request.LeadId);

        var quiz = await _quizzes.GetByIdAsync(request.QuizId, cancellationToken)
            ?? throw new NotFoundException("Quiz", request.QuizId);

        var groupedAnswers = request.Answers.GroupBy(x => x.QuestionId).ToList();
        if (groupedAnswers.Count != request.Answers.Count)
        {
            throw new ValidationException("Each question can be answered only once.");
        }

        var answersByQuestion = groupedAnswers.ToDictionary(x => x.Key, x => x.First().AnswerOptionId);
        var questionIds = quiz.Questions.Select(x => x.Id).ToHashSet();
        if (!questionIds.SetEquals(answersByQuestion.Keys))
        {
            throw new ValidationException("The request must answer every question in the quiz exactly once.");
        }

        var questionsById = quiz.Questions.ToDictionary(x => x.Id);
        var createdResponses = new List<QuizResponse>();
        var responseDtos = new List<QuizResponseDto>();

        foreach (var (questionId, answerOptionId) in answersByQuestion)
        {
            var question = questionsById[questionId];
            var option = question.AnswerOptions.FirstOrDefault(x => x.Id == answerOptionId);
            if (option is null)
            {
                throw new ValidationException($"Answer option '{answerOptionId}' does not belong to question '{questionId}'.");
            }

            var response = new QuizResponse
            {
                LeadId = request.LeadId,
                QuizId = request.QuizId,
                QuestionId = questionId,
                AnswerOptionId = answerOptionId,
                Score = option.Score
            };

            createdResponses.Add(response);
            responseDtos.Add(new QuizResponseDto(
                response.Id,
                response.LeadId,
                response.QuizId,
                response.QuestionId,
                question.Text,
                response.AnswerOptionId,
                option.Text,
                response.Score,
                response.CreatedAt));
        }

        await _responses.ReplaceLeadQuizResponsesAsync(request.LeadId, request.QuizId, createdResponses, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var score = createdResponses.Sum(x => x.Score);
        return new QuizSubmissionResultDto(request.LeadId, request.QuizId, score, GetInitialSegment(score), responseDtos);
    }

    public async Task<IReadOnlyList<QuizResponseDto>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken)
    {
        _ = await _leads.GetByIdAsync(leadId, cancellationToken)
            ?? throw new NotFoundException("Lead", leadId);

        var responses = await _responses.GetByLeadIdAsync(leadId, cancellationToken);
        return responses.Select(ToDto).ToList();
    }

    private static QuizResponseDto ToDto(QuizResponse response)
    {
        return new QuizResponseDto(
            response.Id,
            response.LeadId,
            response.QuizId,
            response.QuestionId,
            response.Question.Text,
            response.AnswerOptionId,
            response.AnswerOption.Text,
            response.Score,
            response.CreatedAt);
    }

    private static string GetInitialSegment(int score)
    {
        return score switch
        {
            <= 8 => "Curious beginner",
            <= 16 => "Problem aware",
            <= 24 => "Solution aware",
            _ => "Ready to buy"
        };
    }
}
