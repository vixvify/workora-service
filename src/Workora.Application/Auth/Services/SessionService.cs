using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Factories;
using Workora.Application.Auth.Repositories;
using Workora.Application.Auth.Security;

namespace Workora.Application.Auth.Services;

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

        return SessionResponseFactory.FromToken(token, expiresAt);
    }

    public async Task<SessionIdentity?> GetSessionAsync(string token, CancellationToken ct)
    {
        var user = await repository.FindSessionUserAsync(AuthTokens.Digest(token), clock.GetUtcNow().UtcDateTime, ct);
        return user is null ? null : SessionResponseFactory.FromUser(user);
    }

    public Task LogoutAsync(string token, CancellationToken ct) =>
        repository.RevokeSessionAsync(AuthTokens.Digest(token), ct);
}
