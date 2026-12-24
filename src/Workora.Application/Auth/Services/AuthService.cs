using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Factories;
using Workora.Application.Auth.Integrations;
using Workora.Application.Auth.Repositories;
using Workora.Application.Common.Validation;

namespace Workora.Application.Auth.Services;

public sealed class AuthService(IAuthRepository repository, IPasswordCredentials passwords, SessionService sessions)
{
    public async Task<bool> RegisterAsync(string name, string email, string password, CancellationToken ct)
    {
        var user = AccountProfile.Create(name, email);
        user.PasswordHash = passwords.Hash(user, password);
        return await repository.TryAddUserAsync(user, ct);
    }

    public async Task<SessionResponse?> LoginAsync(string email, string password, CancellationToken ct)
    {
        var user = await repository.FindByEmailAsync(EmailAddressSchema.Normalize(email), ct);
        if (!passwords.Verify(user, password, out var needsRehash) || user is not { IsActive: true }) return null;

        if (needsRehash)
        {
            await repository.UpdatePasswordHashAsync(user.Id, user.PasswordHash!, passwords.Hash(user, password), ct);
        }

        return await sessions.CreateAsync(user.Id, ct);
    }
}
