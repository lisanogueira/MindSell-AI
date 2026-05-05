using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Interfaces.Repositories;

public interface ILeadRepository
{
    Task<Lead?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Lead?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
    Task AddAsync(Lead lead, CancellationToken cancellationToken);
}
