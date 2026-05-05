using MindSellAI.Domain.Common;

namespace MindSellAI.Domain.Entities;

public sealed class QuizResponse : Entity
{
    public Guid LeadId { get; set; }
    public Lead Lead { get; set; } = default!;
    public Guid QuizId { get; set; }
    public Quiz Quiz { get; set; } = default!;
    public Guid QuestionId { get; set; }
    public Question Question { get; set; } = default!;
    public Guid AnswerOptionId { get; set; }
    public AnswerOption AnswerOption { get; set; } = default!;
    public int Score { get; set; }
}
