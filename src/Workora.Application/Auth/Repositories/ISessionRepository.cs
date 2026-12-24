using Workora.Domain.Entities;

namespace Workora.Application.Auth.Repositories;

public interface ISessionRepository
{
    Task AddSessionAsync(AuthSession session, DateTime now, CancellationToken ct);
    Task<User?> FindSessionUserAsync(string tokenHash, DateTime now, CancellationToken ct);
    Task RevokeSessionAsync(string tokenHash, CancellationToken ct);
}
