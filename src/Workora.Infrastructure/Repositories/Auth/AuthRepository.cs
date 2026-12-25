using Microsoft.EntityFrameworkCore;
using Workora.Application.Auth.Repositories;
using Workora.Domain.Entities;
using Workora.Infrastructure.Data;

namespace Workora.Infrastructure.Repositories.Auth;

internal sealed class AuthRepository(ApplicationDbContext db) : IAuthRepository
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Email == email, ct);

    public Task<User?> FindByGoogleSubjectAsync(string subject, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.GoogleSubject == subject, ct);

    public async Task AddUserAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            db.Entry(user).State = EntityState.Detached;
            throw;
        }
    }

    public Task UpdatePasswordHashAsync(Guid userId, string previousHash, string updatedHash, CancellationToken ct) =>
        db.Users.Where(user => user.Id == userId && user.PasswordHash == previousHash)
            .ExecuteUpdateAsync(set => set.SetProperty(user => user.PasswordHash, updatedHash)
                .SetProperty(user => user.UpdatedAt, DateTime.UtcNow), ct);
}
