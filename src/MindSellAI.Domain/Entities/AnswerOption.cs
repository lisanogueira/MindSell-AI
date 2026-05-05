using MindSellAI.Domain.Common;

namespace MindSellAI.Domain.Entities;

public sealed class AnswerOption : Entity
{
    public Guid QuestionId { get; set; }
    public Question Question { get; set; } = default!;
    public string Text { get; set; } = string.Empty;
    public int Score { get; set; }
    public string EmotionalTag { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
