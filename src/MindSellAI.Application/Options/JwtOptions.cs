namespace MindSellAI.Application.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "MindSellAI";
    public string Audience { get; set; } = "MindSellAI";
    public string Secret { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 120;
}
