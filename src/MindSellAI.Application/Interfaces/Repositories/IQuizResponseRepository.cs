using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Interfaces.Repositories;

public interface IQuizResponseRepository
{
    Task<IReadOnlyList<QuizResponse>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken);
    Task<int> CountDistinctSubmittedQuizzesAsync(CancellationToken cancellationToken);
    Task ReplaceLeadQuizResponsesAsync(Guid leadId, Guid quizId, IEnumerable<QuizResponse> responses, CancellationToken cancellationToken);
}
