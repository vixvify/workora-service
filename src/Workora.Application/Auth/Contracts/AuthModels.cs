using Workora.Domain.Enums;

namespace Workora.Application.Auth.Contracts;

public sealed record SessionResponse(string Token, DateTime ExpiresAt);
public sealed record SessionUser(Guid Id, string Name, string Email);
public sealed record SessionIdentity(SessionUser User, UserRole Role);
public sealed record GoogleAuthorization(string AuthorizationUrl, string Transaction);
public sealed record GoogleCallback(string Code, string State, string Transaction, string RedirectUri);
public sealed record GoogleIdentity(string Subject, string Email, string Name);

public enum GoogleAuthError
{
    None,
    Unavailable,
    Invalid,
    Conflict
}

public sealed record GoogleCallbackResult(SessionResponse? Session, GoogleAuthError Error);
public sealed record GoogleStartResult(GoogleAuthorization? Authorization, GoogleAuthError Error);
