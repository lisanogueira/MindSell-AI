namespace MindSellAI.Application.DTOs.Leads;

public sealed record CreateLeadRequest(string Name, string Email, string? Phone, string? Source);

public sealed record LeadDto(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string? Source,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ConvertedAt);
