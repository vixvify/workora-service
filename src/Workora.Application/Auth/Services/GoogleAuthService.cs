using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Factories;
using Workora.Application.Auth.Integrations;
using Workora.Application.Auth.Repositories;
using Workora.Application.Auth.Security;

namespace Workora.Application.Auth.Services;

public sealed class GoogleAuthService(IAuthRepository users, IGoogleTransactionRepository transactions,
    IGoogleIdentityProvider google, SessionService sessions, TimeProvider clock)
{
    public async Task<GoogleStartResult> StartGoogleAsync(string redirectUri, CancellationToken ct)
    {
        if (!google.IsConfigured) return new(null, GoogleAuthError.Unavailable);
        if (!google.AllowsCallback(redirectUri)) return new(null, GoogleAuthError.Invalid);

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
        return new(GoogleAuthResponseFactory.CreateAuthorization(url, transaction), GoogleAuthError.None);
    }

    public async Task<GoogleCallbackResult> CompleteGoogleAsync(GoogleCallback callback, CancellationToken ct)
    {
        if (!google.IsConfigured) return new(null, GoogleAuthError.Unavailable);
        if (!google.AllowsCallback(callback.RedirectUri)) return new(null, GoogleAuthError.Invalid);

        var transaction = await transactions.TakeGoogleTransactionAsync(AuthTokens.Digest(callback.Transaction),
            AuthTokens.Digest(callback.State), callback.RedirectUri, clock.GetUtcNow().UtcDateTime, ct);
        if (transaction is null) return new(null, GoogleAuthError.Invalid);

        var identity = await google.ExchangeAsync(callback.Code, transaction.RedirectUri,
            transaction.CodeVerifier, transaction.Nonce, ct);
        if (identity is null) return new(null, GoogleAuthError.Invalid);

        var user = await users.FindByGoogleSubjectAsync(identity.Subject, ct);
        if (user is null)
        {
            var candidate = AccountProfile.Create(
                string.IsNullOrWhiteSpace(identity.Name) ? identity.Email : identity.Name, identity.Email);
            candidate.GoogleSubject = identity.Subject;
            user = await users.TryAddUserAsync(candidate, ct)
                ? candidate
                : await users.FindByGoogleSubjectAsync(identity.Subject, ct);
            if (user is null) return new(null, GoogleAuthError.Conflict);
        }

        if (!user.IsActive) return new(null, GoogleAuthError.Invalid);
        return new(await sessions.CreateAsync(user.Id, ct), GoogleAuthError.None);
    }
}
