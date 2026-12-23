using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Workora.Application.Auth;
using Workora.Application.Repositories;
using Workora.Domain.Entities;

namespace Workora.Application.Services;

public sealed class AuthService(IAuthRepository repository, IPasswordCredentials passwords,
    IGoogleIdentityProvider google, TimeProvider clock)
{
    public static bool IsEmail(string value) => value.Length <= 254
        && MailAddress.TryCreate(value, out var address) && address.Address == value && address.Host.Contains('.');

    public async Task<bool> RegisterAsync(string name, string email, string password, CancellationToken ct)
    {
        var user = CreateUser(name, email);
        user.PasswordHash = passwords.Hash(user, password);
        return await repository.TryAddUserAsync(user, ct);
    }

    public async Task<SessionResponse?> LoginAsync(string email, string password, CancellationToken ct)
    {
        var user = await repository.FindByEmailAsync(NormalizeEmail(email), ct);
        if (!passwords.Verify(user, password, out var needsRehash) || user is not { IsActive: true }) return null;

        if (needsRehash)
        {
            await repository.UpdatePasswordHashAsync(user.Id, user.PasswordHash!, passwords.Hash(user, password), ct);
        }

        return await CreateSessionAsync(user.Id, ct);
    }

    public async Task<SessionUser?> GetSessionAsync(string token, CancellationToken ct)
    {
        var user = await repository.FindSessionUserAsync(Digest(token), UtcNow, ct);
        return user is null ? null : new(user.Id, LimitName($"{user.FirstName} {user.LastName}".Trim()), user.Email);
    }

    public Task LogoutAsync(string token, CancellationToken ct) => repository.RevokeSessionAsync(Digest(token), ct);

    public async Task<GoogleStartResult> StartGoogleAsync(string redirectUri, CancellationToken ct)
    {
        if (!google.IsConfigured) return new(null, GoogleAuthError.Unavailable);
        if (!google.AllowsCallback(redirectUri)) return new(null, GoogleAuthError.Invalid);

        var transaction = NewToken();
        var state = NewToken();
        var verifier = NewToken();
        var nonce = NewToken();
        var now = UtcNow;
        await repository.AddGoogleTransactionAsync(new()
        {
            TokenHash = Digest(transaction), StateHash = Digest(state), CodeVerifier = verifier,
            Nonce = nonce, RedirectUri = redirectUri, ExpiresAt = now.AddMinutes(10)
        }, now, ct);

        var url = google.GetAuthorizationUrl(redirectUri, state, nonce,
            Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier))));
        return new(new(url, transaction), GoogleAuthError.None);
    }

    public async Task<GoogleCallbackResult> CompleteGoogleAsync(GoogleCallback callback, CancellationToken ct)
    {
        if (!google.IsConfigured) return new(null, GoogleAuthError.Unavailable);
        if (!google.AllowsCallback(callback.RedirectUri)) return new(null, GoogleAuthError.Invalid);

        var transaction = await repository.TakeGoogleTransactionAsync(Digest(callback.Transaction),
            Digest(callback.State), callback.RedirectUri, UtcNow, ct);
        if (transaction is null) return new(null, GoogleAuthError.Invalid);

        var identity = await google.ExchangeAsync(callback.Code, transaction.RedirectUri,
            transaction.CodeVerifier, transaction.Nonce, ct);
        if (identity is null || !IsEmail(NormalizeEmail(identity.Email))) return new(null, GoogleAuthError.Invalid);

        var user = await repository.FindByGoogleSubjectAsync(identity.Subject, ct);
        if (user is null)
        {
            var candidate = CreateUser(string.IsNullOrWhiteSpace(identity.Name) ? identity.Email : identity.Name, identity.Email);
            candidate.GoogleSubject = identity.Subject;
            user = await repository.TryAddUserAsync(candidate, ct)
                ? candidate
                : await repository.FindByGoogleSubjectAsync(identity.Subject, ct);
            if (user is null) return new(null, GoogleAuthError.Conflict);
        }

        if (!user.IsActive) return new(null, GoogleAuthError.Invalid);
        return new(await CreateSessionAsync(user.Id, ct), GoogleAuthError.None);
    }

    private DateTime UtcNow => clock.GetUtcNow().UtcDateTime;

    private async Task<SessionResponse> CreateSessionAsync(Guid userId, CancellationToken ct)
    {
        var token = NewToken();
        var now = UtcNow;
        var expiresAt = now.AddDays(7);
        await repository.AddSessionAsync(new() { TokenHash = Digest(token), UserId = userId, ExpiresAt = expiresAt }, now, ct);
        return new(token, expiresAt);
    }

    private static User CreateUser(string name, string email)
    {
        var names = LimitName(name.Trim()).Split(' ', 2, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return new() { FirstName = names[0], LastName = names.Length == 2 ? names[1] : "", Email = NormalizeEmail(email) };
    }

    private static string LimitName(string name)
    {
        if (name.Length <= 100) return name;
        return name[..(char.IsHighSurrogate(name[99]) ? 99 : 100)];
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
    private static string NewToken() => Base64Url(RandomNumberGenerator.GetBytes(32));
    private static string Digest(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
