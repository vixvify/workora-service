using Microsoft.EntityFrameworkCore;
using Npgsql;
using Workora.Domain.Entities;
using Workora.Infrastructure.Data;
using Workora.Application.Auth.Repositories;

namespace Workora.Infrastructure.Repositories.Auth;

internal sealed class AuthRepository(ApplicationDbContext db) : IAuthRepository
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

    public Task UpdatePasswordHashAsync(Guid userId, string previousHash, string updatedHash, CancellationToken ct) =>
        db.Users.Where(user => user.Id == userId && user.PasswordHash == previousHash)
            .ExecuteUpdateAsync(set => set.SetProperty(user => user.PasswordHash, updatedHash)
                .SetProperty(user => user.UpdatedAt, DateTime.UtcNow), ct);
}
