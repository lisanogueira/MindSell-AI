using MindSellAI.Application.DTOs.QuizResponses;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Services;
using MindSellAI.Domain.Entities;
using MindSellAI.Domain.Enums;
using Xunit;

namespace MindSellAI.Tests;

public sealed class QuizResponseServiceTests
{
    [Fact]
    public async Task SubmitAsync_calculates_score_and_replaces_previous_answers()
    {
        var leadId = Guid.NewGuid();
        var quizId = Guid.NewGuid();
        var questionOneId = Guid.NewGuid();
        var questionTwoId = Guid.NewGuid();
        var optionOneId = Guid.NewGuid();
        var optionTwoId = Guid.NewGuid();

        var lead = new Lead { Id = leadId, Name = "Lead", Email = "lead@example.com" };
        var quiz = new Quiz
        {
            Id = quizId,
            Title = "Quiz",
            Slug = "quiz",
            Description = "Quiz test",
            Questions = new List<Question>
            {
                new()
                {
                    Id = questionOneId,
                    QuizId = quizId,
                    Text = "Question one",
                    SortOrder = 1,
                    Type = QuestionType.SingleChoice,
                    AnswerOptions = new List<AnswerOption>
                    {
                        new() { Id = optionOneId, QuestionId = questionOneId, Text = "Answer one", Score = 5, EmotionalTag = "clarity" }
                    }
                },
                new()
                {
                    Id = questionTwoId,
                    QuizId = quizId,
                    Text = "Question two",
                    SortOrder = 2,
                    Type = QuestionType.SingleChoice,
                    AnswerOptions = new List<AnswerOption>
                    {
                        new() { Id = optionTwoId, QuestionId = questionTwoId, Text = "Answer two", Score = 4, EmotionalTag = "urgency" }
                    }
                }
            }
        };

        var responses = new FakeQuizResponseRepository();
        var service = new QuizResponseService(
            new FakeLeadRepository(lead),
            new FakeQuizRepository(quiz),
            responses,
            new FakeUnitOfWork());

        var result = await service.SubmitAsync(
            new SubmitQuizResponseRequest(
                leadId,
                quizId,
                new[]
                {
                    new QuizAnswerRequest(questionOneId, optionOneId),
                    new QuizAnswerRequest(questionTwoId, optionTwoId)
                }),
            CancellationToken.None);

        Assert.Equal(9, result.InitialScore);
        Assert.Equal("Problem aware", result.InitialSegment);
        Assert.Equal(2, responses.Stored.Count);
        Assert.All(responses.Stored, response => Assert.Equal(leadId, response.LeadId));
    }

    private sealed class FakeLeadRepository : ILeadRepository
    {
        private readonly Lead _lead;

        public FakeLeadRepository(Lead lead)
        {
            _lead = lead;
        }

        public Task<Lead?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<Lead?>(_lead);
        public Task<Lead?> GetByEmailAsync(string email, CancellationToken cancellationToken) => Task.FromResult<Lead?>(null);
        public Task<int> CountAsync(CancellationToken cancellationToken) => Task.FromResult(1);
        public Task AddAsync(Lead lead, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeQuizRepository : IQuizRepository
    {
        private readonly Quiz _quiz;

        public FakeQuizRepository(Quiz quiz)
        {
            _quiz = quiz;
        }

        public Task<IReadOnlyList<Quiz>> ListAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Quiz>>(new[] { _quiz });
        public Task<Quiz?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<Quiz?>(_quiz);
        public Task<Quiz?> GetBySlugAsync(string slug, CancellationToken cancellationToken) => Task.FromResult<Quiz?>(null);
        public Task AddAsync(Quiz quiz, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeQuizResponseRepository : IQuizResponseRepository
    {
        public List<QuizResponse> Stored { get; } = new();

        public Task<IReadOnlyList<QuizResponse>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<QuizResponse>>(Stored);
        }

        public Task<int> CountDistinctSubmittedQuizzesAsync(CancellationToken cancellationToken) => Task.FromResult(1);

        public Task ReplaceLeadQuizResponsesAsync(Guid leadId, Guid quizId, IEnumerable<QuizResponse> responses, CancellationToken cancellationToken)
        {
            Stored.Clear();
            Stored.AddRange(responses);
            return Task.CompletedTask;
        }
    }
}
