using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindSellAI.Application.DTOs.QuizResponses;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Api.Controllers;

[ApiController]
[Route("api/quiz-responses")]
public sealed class QuizResponsesController : ControllerBase
{
    private readonly IQuizResponseService _quizResponseService;

    public QuizResponsesController(IQuizResponseService quizResponseService)
    {
        _quizResponseService = quizResponseService;
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType<QuizSubmissionResultDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<QuizSubmissionResultDto>> Submit(
        SubmitQuizResponseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _quizResponseService.SubmitAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("lead/{leadId:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType<IReadOnlyList<QuizResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QuizResponseDto>>> GetByLeadId(
        Guid leadId,
        CancellationToken cancellationToken)
    {
        var responses = await _quizResponseService.GetByLeadIdAsync(leadId, cancellationToken);
        return Ok(responses);
    }
}
