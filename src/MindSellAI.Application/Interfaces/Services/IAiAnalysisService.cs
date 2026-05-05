using MindSellAI.Application.DTOs.Ai;

namespace MindSellAI.Application.Interfaces.Services;

public interface IAiAnalysisService
{
    Task<AiAnalysisDto> AnalyzeLeadAsync(Guid leadId, CancellationToken cancellationToken);
    Task<AiAnalysisDto> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken);
}
