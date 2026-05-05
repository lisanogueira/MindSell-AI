using MindSellAI.Domain.Common;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Domain.Entities;

public sealed class Question : Entity
{
    public Guid QuizId { get; set; }
    public Quiz Quiz { get; set; } = default!;
    public string Text { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public QuestionType Type { get; set; } = QuestionType.SingleChoice;
    public ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();
}
