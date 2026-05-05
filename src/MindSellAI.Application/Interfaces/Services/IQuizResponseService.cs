using MindSellAI.Application.DTOs.QuizResponses;

namespace MindSellAI.Application.Interfaces.Services;

public interface IQuizResponseService
{
    Task<QuizSubmissionResultDto> SubmitAsync(SubmitQuizResponseRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<QuizResponseDto>> GetByLeadIdAsync(Guid leadId, CancellationToken cancellationToken);
}
