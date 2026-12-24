using Workora.Domain.Entities;

namespace Workora.Application.Auth.Repositories;

public interface IAuthRepository
{
    Task<User?> FindByEmailAsync(string email, CancellationToken ct);
    Task<User?> FindByGoogleSubjectAsync(string subject, CancellationToken ct);
    Task<bool> TryAddUserAsync(User user, CancellationToken ct);
    Task UpdatePasswordHashAsync(Guid userId, string previousHash, string updatedHash, CancellationToken ct);
}
