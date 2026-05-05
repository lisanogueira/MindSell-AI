using MindSellAI.Domain.Common;

namespace MindSellAI.Domain.Entities;

public sealed class Quiz : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}
