using MindSellAI.Application.DTOs.Quizzes;

namespace MindSellAI.Application.Interfaces.Services;

public interface IQuizService
{
    Task<QuizDto> CreateAsync(CreateQuizRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<QuizDto>> ListAsync(CancellationToken cancellationToken);
    Task<QuizDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
