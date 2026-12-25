using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Errors;
using Workora.Application.Auth.Factories;
using Workora.Application.Auth.Integrations;
using Workora.Application.Auth.Repositories;
using Workora.Application.Auth.Security;
using Workora.Application.Auth.Validation;

namespace Workora.Application.Auth.Services;

public sealed class GoogleAuthService(IAuthRepository users, IGoogleTransactionRepository transactions,
    IGoogleIdentityProvider google, SessionService sessions, TimeProvider clock, IAccountConflicts conflicts)
{
    public async Task<GoogleAuthorization> StartGoogleAsync(string redirectUri, CancellationToken ct)
    {
        if (!google.IsConfigured) throw AuthErrors.GoogleUnavailable();
        if (!google.AllowsCallback(redirectUri)) throw AuthErrors.GoogleFailed();

        var transaction = AuthTokens.Create();
        var state = AuthTokens.Create();
        var verifier = AuthTokens.Create();
        var nonce = AuthTokens.Create();
        var now = clock.GetUtcNow().UtcDateTime;
        await transactions.AddGoogleTransactionAsync(new()
        {
            TokenHash = AuthTokens.Digest(transaction),
            StateHash = AuthTokens.Digest(state),
            CodeVerifier = verifier,
            Nonce = nonce,
            RedirectUri = redirectUri,
            ExpiresAt = now.AddMinutes(10)
        }, now, ct);

        var url = google.GetAuthorizationUrl(redirectUri, state, nonce, AuthTokens.CodeChallenge(verifier));
        return GoogleAuthResponseFactory.CreateAuthorization(url, transaction);
    }

    public async Task<SessionResponse> CompleteGoogleAsync(GoogleCallback callback, CancellationToken ct)
    {
        if (!google.IsConfigured) throw AuthErrors.GoogleUnavailable();
        if (!AuthValueSchemas.IsGoogleCallback(callback) || !google.AllowsCallback(callback.RedirectUri))
            throw AuthErrors.GoogleFailed();

        var transaction = await transactions.TakeGoogleTransactionAsync(AuthTokens.Digest(callback.Transaction),
            AuthTokens.Digest(callback.State), callback.RedirectUri, clock.GetUtcNow().UtcDateTime, ct);
        if (transaction is null) throw AuthErrors.GoogleFailed();

        var identity = await google.ExchangeAsync(callback.Code, transaction.RedirectUri,
            transaction.CodeVerifier, transaction.Nonce, ct);
        if (identity is null) throw AuthErrors.GoogleFailed();

        var user = await users.FindByGoogleSubjectAsync(identity.Subject, ct);
        if (user is null)
        {
            var candidate = AccountProfile.Create(
                string.IsNullOrWhiteSpace(identity.Name) ? identity.Email : identity.Name, identity.Email);
            candidate.GoogleSubject = identity.Subject;
            try
            {
                await users.AddUserAsync(candidate, ct);
                user = candidate;
            }
            catch (Exception error) when (conflicts.IsDuplicateAccount(error))
            {
                user = await users.FindByGoogleSubjectAsync(identity.Subject, ct)
                    ?? throw AuthErrors.EmailAlreadyExists();
            }
        }

        if (!user.IsActive) throw AuthErrors.GoogleFailed();
        return await sessions.CreateAsync(user.Id, ct);
    }
}
