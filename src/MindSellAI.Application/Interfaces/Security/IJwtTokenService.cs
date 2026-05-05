using MindSellAI.Domain.Entities;

namespace MindSellAI.Application.Interfaces.Security;

public interface IJwtTokenService
{
    (string Token, DateTimeOffset ExpiresAt) Generate(User user);
}
