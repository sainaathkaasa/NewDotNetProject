namespace NewDotNetRandomProject.Data;

public sealed class JwtOptions
{
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required string Secret { get; init; }
    public int ExpiryMinutes { get; init; } = 60;
}
