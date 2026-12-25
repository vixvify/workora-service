using System.Diagnostics.CodeAnalysis;
using System.Text;
using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Errors;
using Workora.Application.Common.Validation;

namespace Workora.Application.Auth.Validation;

public static class AuthValueSchemas
{
    public const int DisplayNameMaxLength = 100;
    public const int RegistrationPasswordMinLength = 15;
    public const int RegistrationPasswordMaxLength = 128;
    public const int PasswordMaxLength = RegistrationPasswordMaxLength * 2;
    public const int RedirectUriMaxLength = 2048;
    public const int GoogleCodeMaxLength = 4096;

    public static bool IsDisplayName([NotNullWhen(true)] string? value) =>
        value is { Length: <= DisplayNameMaxLength } && value.Trim() is { Length: >= 2 } name && !name.Any(char.IsControl);

    public static bool IsEmail([NotNullWhen(true)] string? value) =>
        value is { Length: <= EmailAddressSchema.MaxLength } && EmailAddressSchema.IsValid(value.Trim());

    public static bool IsLoginPassword([NotNullWhen(true)] string? value) =>
        value is { Length: <= PasswordMaxLength } && !string.IsNullOrWhiteSpace(value);

    public static bool IsRegistrationPassword([NotNullWhen(true)] string? value) =>
        IsLoginPassword(value) && value.EnumerateRunes().Count() is >= RegistrationPasswordMinLength and <= RegistrationPasswordMaxLength;

    internal static string ValidateRegistration(string name, string email, string password)
    {
        if (!IsDisplayName(name) || !IsEmail(email) || !IsRegistrationPassword(password))
            throw AuthErrors.InvalidRegistration();

        var normalizedEmail = EmailAddressSchema.Normalize(email);
        if (IsAccountIdentifier(password, name, normalizedEmail))
            throw AuthErrors.WeakPassword();

        return normalizedEmail;
    }

    internal static string ValidateLogin(string email, string password)
    {
        if (!IsEmail(email) || !IsLoginPassword(password))
            throw AuthErrors.InvalidCredentials();

        return EmailAddressSchema.Normalize(email);
    }

    private static bool IsAccountIdentifier(string password, string name, string email) =>
        password.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)
        || password.Equals(email, StringComparison.OrdinalIgnoreCase)
        || password.Equals(email[..email.LastIndexOf('@')], StringComparison.OrdinalIgnoreCase);

    public static bool IsToken(string? value) => value is { Length: >= 32 and <= 2048 }
        && value.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_' or '.' or '~');

    public static bool IsGoogleCallbackUri(string value) => value is { Length: <= RedirectUriMaxLength }
        && Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || (uri.IsLoopback && uri.Scheme == Uri.UriSchemeHttp))
        && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0;

    internal static bool IsGoogleCallback(GoogleCallback callback) =>
        callback.Code is { Length: <= GoogleCodeMaxLength } && !string.IsNullOrWhiteSpace(callback.Code)
        && IsToken(callback.State) && IsToken(callback.Transaction) && IsGoogleCallbackUri(callback.RedirectUri);

    public static GoogleIdentity? ParseGoogleIdentity(string? subject, string? email, string? name)
    {
        var normalizedEmail = email is null ? null : EmailAddressSchema.Normalize(email);
        return !string.IsNullOrWhiteSpace(subject) && subject.Length <= 255 && EmailAddressSchema.IsValid(normalizedEmail)
            ? new(subject, normalizedEmail, name ?? "")
            : null;
    }
}
