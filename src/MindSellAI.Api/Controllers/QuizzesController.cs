using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindSellAI.Application.DTOs.Quizzes;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Api.Controllers;

[ApiController]
[Route("api/quizzes")]
public sealed class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;

    public QuizzesController(IQuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType<QuizDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<QuizDto>> Create(CreateQuizRequest request, CancellationToken cancellationToken)
    {
        var quiz = await _quizService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = quiz.Id }, quiz);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<IReadOnlyList<QuizDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QuizDto>>> List(CancellationToken cancellationToken)
    {
        var quizzes = await _quizService.ListAsync(cancellationToken);
        return Ok(quizzes);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType<QuizDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<QuizDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var quiz = await _quizService.GetByIdAsync(id, cancellationToken);
        return Ok(quiz);
    }
}
