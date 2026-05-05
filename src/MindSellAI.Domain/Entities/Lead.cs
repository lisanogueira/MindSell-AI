using MindSellAI.Domain.Common;

namespace MindSellAI.Domain.Entities;

public sealed class Lead : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Source { get; set; }
    public DateTimeOffset? ConvertedAt { get; set; }
    public ICollection<QuizResponse> QuizResponses { get; set; } = new List<QuizResponse>();
    public AiAnalysis? AiAnalysis { get; set; }
}
