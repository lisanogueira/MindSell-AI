using MindSellAI.Application.DTOs.Dashboard;

namespace MindSellAI.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken);
}
