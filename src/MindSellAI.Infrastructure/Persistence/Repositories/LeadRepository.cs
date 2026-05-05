using Microsoft.EntityFrameworkCore;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Infrastructure.Persistence.Repositories;

public sealed class LeadRepository : ILeadRepository
{
    private readonly AppDbContext _dbContext;

    public LeadRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Lead?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Leads.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Lead?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _dbContext.Leads.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return _dbContext.Leads.CountAsync(cancellationToken);
    }

    public Task AddAsync(Lead lead, CancellationToken cancellationToken)
    {
        return _dbContext.Leads.AddAsync(lead, cancellationToken).AsTask();
    }
}
