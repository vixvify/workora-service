using Workora.Application.Auth.Contracts;
using Workora.Application.Common.Validation;

namespace Workora.Application.Auth.Validation;

public static class AuthValueSchemas
{
    public const int DisplayNameMaxLength = 100;

    public static bool IsToken(string? value) => value is { Length: >= 32 and <= 2048 }
        && value.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_' or '.' or '~');

    public static bool IsGoogleCallbackUri(string value) => Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || (uri.IsLoopback && uri.Scheme == Uri.UriSchemeHttp))
        && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0;

    public static GoogleIdentity? ParseGoogleIdentity(string? subject, string? email, string? name)
    {
        var normalizedEmail = email is null ? null : EmailAddressSchema.Normalize(email);
        return !string.IsNullOrWhiteSpace(subject) && subject.Length <= 255 && EmailAddressSchema.IsValid(normalizedEmail)
            ? new(subject, normalizedEmail, name ?? "")
            : null;
    }
}
