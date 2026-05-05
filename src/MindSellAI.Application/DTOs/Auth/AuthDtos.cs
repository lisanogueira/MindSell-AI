namespace MindSellAI.Application.DTOs.Auth;

public sealed record RegisterRequest(string Name, string Email, string Password);

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(
    Guid UserId,
    string Name,
    string Email,
    string Role,
    string Token,
    DateTimeOffset ExpiresAt);
