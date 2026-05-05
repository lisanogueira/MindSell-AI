using MindSellAI.Application.DTOs.Leads;

namespace MindSellAI.Application.Interfaces.Services;

public interface ILeadService
{
    Task<LeadDto> CreateAsync(CreateLeadRequest request, CancellationToken cancellationToken);
    Task<LeadDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
