using Workora.Domain.Entities;

namespace Workora.Application.Repositories;

public interface IAuthRepository
{
    Task<User?> FindByEmailAsync(string email, CancellationToken ct);
    Task<User?> FindByGoogleSubjectAsync(string subject, CancellationToken ct);
    Task<bool> TryAddUserAsync(User user, CancellationToken ct);
    Task AddSessionAsync(AuthSession session, DateTime now, CancellationToken ct);
    Task<User?> FindSessionUserAsync(string tokenHash, DateTime now, CancellationToken ct);
    Task RevokeSessionAsync(string tokenHash, CancellationToken ct);
    Task UpdatePasswordHashAsync(Guid userId, string previousHash, string updatedHash, CancellationToken ct);
    Task AddGoogleTransactionAsync(GoogleAuthTransaction transaction, DateTime now, CancellationToken ct);
    Task<GoogleAuthTransaction?> TakeGoogleTransactionAsync(string tokenHash, string stateHash, string redirectUri,
        DateTime now, CancellationToken ct);
}
