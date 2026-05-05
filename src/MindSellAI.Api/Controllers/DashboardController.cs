using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindSellAI.Application.DTOs.Dashboard;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = nameof(UserRole.Admin))]
public sealed class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    [ProducesResponseType<DashboardSummaryDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }

    [HttpGet("total-leads")]
    [ProducesResponseType<int>(StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> GetTotalLeads(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary.TotalLeads);
    }

    [HttpGet("quizzes-answered")]
    [ProducesResponseType<int>(StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> GetQuizzesAnswered(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary.QuizzesAnswered);
    }

    [HttpGet("main-pains")]
    [ProducesResponseType<IReadOnlyList<RankedItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RankedItemDto>>> GetMainPains(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary.MainPains);
    }

    [HttpGet("recommended-products")]
    [ProducesResponseType<IReadOnlyList<RankedItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RankedItemDto>>> GetRecommendedProducts(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary.RecommendedProducts);
    }

    [HttpGet("conversion-rate")]
    [ProducesResponseType<decimal>(StatusCodes.Status200OK)]
    public async Task<ActionResult<decimal>> GetConversionRate(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary.SimulatedConversionRate);
    }
}
