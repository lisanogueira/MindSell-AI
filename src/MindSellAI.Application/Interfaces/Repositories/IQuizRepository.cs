using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Interfaces.Repositories;

public interface IQuizRepository
{
    Task<IReadOnlyList<Quiz>> ListAsync(CancellationToken cancellationToken);
    Task<Quiz?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Quiz?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
    Task AddAsync(Quiz quiz, CancellationToken cancellationToken);
}
