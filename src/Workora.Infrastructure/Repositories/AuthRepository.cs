using Microsoft.EntityFrameworkCore;
using Npgsql;
using Workora.Application.Repositories;
using Workora.Domain.Entities;
using Workora.Infrastructure.Data;

namespace Workora.Infrastructure.Repositories;

public sealed class AuthRepository(ApplicationDbContext db) : IAuthRepository
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Email == email, ct);

    public Task<User?> FindByGoogleSubjectAsync(string subject, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.GoogleSubject == subject, ct);

    public async Task<bool> TryAddUserAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "ux_users_email" or "ux_users_google_subject"
        })
        {
            db.Entry(user).State = EntityState.Detached;
            return false;
        }
    }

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

    public Task UpdatePasswordHashAsync(Guid userId, string previousHash, string updatedHash, CancellationToken ct) =>
        db.Users.Where(user => user.Id == userId && user.PasswordHash == previousHash)
            .ExecuteUpdateAsync(set => set.SetProperty(user => user.PasswordHash, updatedHash)
                .SetProperty(user => user.UpdatedAt, DateTime.UtcNow), ct);

    public async Task AddGoogleTransactionAsync(GoogleAuthTransaction transaction, DateTime now, CancellationToken ct)
    {
        await db.GoogleAuthTransactions.Where(value => value.ExpiresAt <= now).ExecuteDeleteAsync(ct);
        db.GoogleAuthTransactions.Add(transaction);
        await db.SaveChangesAsync(ct);
    }

    public async Task<GoogleAuthTransaction?> TakeGoogleTransactionAsync(string tokenHash, string stateHash,
        string redirectUri, DateTime now, CancellationToken ct)
    {
        var matches = db.GoogleAuthTransactions.Where(value => value.TokenHash == tokenHash && value.StateHash == stateHash
            && value.RedirectUri == redirectUri && value.ExpiresAt > now);
        var transaction = await matches.AsNoTracking().SingleOrDefaultAsync(ct);
        return transaction is not null && await matches.ExecuteDeleteAsync(ct) == 1 ? transaction : null;
    }
}
