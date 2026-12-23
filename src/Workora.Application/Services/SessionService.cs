using Workora.Application.Auth;
using Workora.Application.Repositories;

namespace Workora.Application.Services;

public sealed class SessionService(ISessionRepository repository, TimeProvider clock)
{
    internal async Task<SessionResponse> CreateAsync(Guid userId, CancellationToken ct)
    {
        var token = AuthTokens.Create();
        var now = clock.GetUtcNow().UtcDateTime;
        var expiresAt = now.AddDays(7);
        await repository.AddSessionAsync(new()
        {
            TokenHash = AuthTokens.Digest(token),
            UserId = userId,
            ExpiresAt = expiresAt
        }, now, ct);

        return new(token, expiresAt);
    }

    public async Task<SessionIdentity?> GetSessionAsync(string token, CancellationToken ct)
    {
        var user = await repository.FindSessionUserAsync(AuthTokens.Digest(token), clock.GetUtcNow().UtcDateTime, ct);
        return user is null ? null : AccountProfile.ToSessionIdentity(user);
    }

    public Task LogoutAsync(string token, CancellationToken ct) =>
        repository.RevokeSessionAsync(AuthTokens.Digest(token), ct);
}
