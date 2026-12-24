using Microsoft.EntityFrameworkCore;
using Workora.Domain.Entities;
using Workora.Infrastructure.Data;
using Workora.Application.Auth.Repositories;

namespace Workora.Infrastructure.Repositories.Auth;

internal sealed class SessionRepository(ApplicationDbContext db) : ISessionRepository
{
    public async Task AddSessionAsync(AuthSession session, DateTime now, CancellationToken ct)
    {
        await db.AuthSessions.Where(value => value.ExpiresAt <= now).ExecuteDeleteAsync(ct);
        db.AuthSessions.Add(session);
        await db.SaveChangesAsync(ct);
    }

    public Task<User?> FindSessionUserAsync(string tokenHash, DateTime now, CancellationToken ct) =>
        db.AuthSessions.AsNoTracking()
            .Where(session => session.TokenHash == tokenHash && session.ExpiresAt > now && session.User.IsActive)
            .Select(session => session.User).SingleOrDefaultAsync(ct);

    public Task RevokeSessionAsync(string tokenHash, CancellationToken ct) =>
        db.AuthSessions.Where(session => session.TokenHash == tokenHash).ExecuteDeleteAsync(ct);
}
