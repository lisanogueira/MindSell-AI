using Microsoft.EntityFrameworkCore;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.Persistence.Repositories;

public sealed class QuizRepository : IQuizRepository
{
    private readonly AppDbContext _dbContext;

    public QuizRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Quiz>> ListAsync(CancellationToken cancellationToken)
    {
        return await QueryWithDetails()
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Quiz?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return QueryWithDetails()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Quiz?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        return _dbContext.Quizzes.FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);
    }

    public Task AddAsync(Quiz quiz, CancellationToken cancellationToken)
    {
        return _dbContext.Quizzes.AddAsync(quiz, cancellationToken).AsTask();
    }

    private IQueryable<Quiz> QueryWithDetails()
    {
        return _dbContext.Quizzes
            .Include(x => x.Questions)
            .ThenInclude(x => x.AnswerOptions);
    }
}
