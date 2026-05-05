using MindSellAI.Application.Common.Exceptions;
using MindSellAI.Application.DTOs.Leads;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Services;

public sealed class LeadService : ILeadService
{
    private readonly ILeadRepository _leads;
    private readonly IUnitOfWork _unitOfWork;

    public LeadService(ILeadRepository leads, IUnitOfWork unitOfWork)
    {
        _leads = leads;
        _unitOfWork = unitOfWork;
    }

    public async Task<LeadDto> CreateAsync(CreateLeadRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var existing = await _leads.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            throw new ConflictException("A lead with this email already exists.");
        }

        var lead = new Lead
        {
            Name = request.Name.Trim(),
            Email = email,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Source = string.IsNullOrWhiteSpace(request.Source) ? null : request.Source.Trim()
        };

        await _leads.AddAsync(lead, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(lead);
    }

    public async Task<LeadDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var lead = await _leads.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Lead", id);

        return ToDto(lead);
    }

    private static LeadDto ToDto(Lead lead)
    {
        return new LeadDto(lead.Id, lead.Name, lead.Email, lead.Phone, lead.Source, lead.CreatedAt, lead.ConvertedAt);
    }
}
