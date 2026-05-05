using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MindSellAI.Application.DTOs.Ai;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Api.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize(Roles = nameof(UserRole.Admin))]
public sealed class AiController : ControllerBase
{
    private readonly IAiAnalysisService _aiAnalysisService;

    public AiController(IAiAnalysisService aiAnalysisService)
    {
        _aiAnalysisService = aiAnalysisService;
    }

    [HttpPost("analyze/{leadId:guid}")]
    [EnableRateLimiting("ai-analysis")]
    [ProducesResponseType<AiAnalysisDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AiAnalysisDto>> Analyze(Guid leadId, CancellationToken cancellationToken)
    {
        var analysis = await _aiAnalysisService.AnalyzeLeadAsync(leadId, cancellationToken);
        return Ok(analysis);
    }

    [HttpGet("analysis/{leadId:guid}")]
    [ProducesResponseType<AiAnalysisDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AiAnalysisDto>> GetAnalysis(Guid leadId, CancellationToken cancellationToken)
    {
        var analysis = await _aiAnalysisService.GetByLeadIdAsync(leadId, cancellationToken);
        return Ok(analysis);
    }
}
