using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Factories;
using Workora.Application.Auth.Repositories;
using Workora.Application.Auth.Security;
using Workora.Application.Auth.Validation;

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
        if (!AuthValueSchemas.IsToken(token)) return null;

        var user = await repository.FindSessionUserAsync(AuthTokens.Digest(token), clock.GetUtcNow().UtcDateTime, ct);
        return user is null ? null : SessionResponseFactory.FromUser(user);
    }

    public Task LogoutAsync(string token, CancellationToken ct) =>
        AuthValueSchemas.IsToken(token) ? repository.RevokeSessionAsync(AuthTokens.Digest(token), ct) : Task.CompletedTask;
}
