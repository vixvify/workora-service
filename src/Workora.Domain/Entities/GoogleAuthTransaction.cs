namespace Workora.Domain.Entities;

public sealed class GoogleAuthTransaction
{
    public required string TokenHash { get; init; }
    public required string StateHash { get; init; }
    public required string CodeVerifier { get; init; }
    public required string Nonce { get; init; }
    public required string RedirectUri { get; init; }
    public DateTime ExpiresAt { get; init; }
}
