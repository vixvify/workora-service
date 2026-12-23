namespace Workora.Domain.Entities;

public sealed class AuthSession
{
    public required string TokenHash { get; init; }
    public Guid UserId { get; init; }
    public DateTime ExpiresAt { get; init; }
    public User User { get; init; } = null!;
}
