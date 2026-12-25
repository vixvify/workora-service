using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Errors;
using Workora.Application.Auth.Integrations;
using Workora.Application.Auth.Repositories;
using Workora.Application.Auth.Validation;

namespace Workora.Application.Auth.Services;

public sealed class AuthService(IAuthRepository repository, IPasswordCredentials passwords, SessionService sessions,
    IAccountConflicts conflicts)
{
    public async Task RegisterAsync(string name, string email, string password, CancellationToken ct)
    {
        var normalizedEmail = AuthValueSchemas.ValidateRegistration(name, email, password);
        var user = AccountProfile.Create(name, normalizedEmail);
        user.PasswordHash = passwords.Hash(user, password);
        try
        {
            await repository.AddUserAsync(user, ct);
        }
        catch (Exception error) when (conflicts.IsDuplicateAccount(error))
        {
            throw AuthErrors.EmailAlreadyExists();
        }
    }

    public async Task<SessionResponse> LoginAsync(string email, string password, CancellationToken ct)
    {
        var normalizedEmail = AuthValueSchemas.ValidateLogin(email, password);
        var user = await repository.FindByEmailAsync(normalizedEmail, ct);
        if (!passwords.Verify(user, password, out var needsRehash) || user is not { IsActive: true }) throw AuthErrors.InvalidCredentials();

        if (needsRehash)
        {
            await repository.UpdatePasswordHashAsync(user.Id, user.PasswordHash!, passwords.Hash(user, password), ct);
        }

        return await sessions.CreateAsync(user.Id, ct);
    }
}
