using MindSellAI.Domain.Common;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Domain.Entities;

public sealed class User : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Admin;
    public DateTimeOffset? LastLoginAt { get; set; }
}
