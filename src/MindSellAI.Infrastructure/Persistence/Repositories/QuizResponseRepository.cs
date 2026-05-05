using Microsoft.EntityFrameworkCore;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.Persistence.Repositories;

public sealed class QuizResponseRepository : IQuizResponseRepository
{
    private readonly AppDbContext _dbContext;

    public QuizResponseRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<QuizResponse>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken)
    {
        return await _dbContext.QuizResponses
            .AsNoTracking()
            .Include(x => x.Quiz)
            .Include(x => x.Question)
            .Include(x => x.AnswerOption)
            .Where(x => x.LeadId == leadId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountDistinctSubmittedQuizzesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.QuizResponses
            .Select(x => new { x.LeadId, x.QuizId })
            .Distinct()
            .CountAsync(cancellationToken);
    }

    public async Task ReplaceLeadQuizResponsesAsync(
        Guid leadId,
        Guid quizId,
        IEnumerable<QuizResponse> responses,
        CancellationToken cancellationToken)
    {
        var existing = await _dbContext.QuizResponses
            .Where(x => x.LeadId == leadId && x.QuizId == quizId)
            .ToListAsync(cancellationToken);

        _dbContext.QuizResponses.RemoveRange(existing);
        await _dbContext.QuizResponses.AddRangeAsync(responses, cancellationToken);
    }
}
