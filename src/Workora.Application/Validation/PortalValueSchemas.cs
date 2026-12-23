using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Net.Mail;
using Workora.Application.Auth;
using Workora.Application.Portal;

namespace Workora.Application.Validation;

public static class PortalValueSchemas
{
    public const int DisplayNameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int TokenMaxLength = 2048;
    public const double LatitudeLimit = 85;
    public const double LongitudeLimit = 180;

    public static bool IsEmail([NotNullWhen(true)] string? value) =>
        value is { Length: <= EmailMaxLength } && MailAddress.TryCreate(value, out var address)
        && address.Address == value && address.Host.Contains('.');

    public static ValidationResult? ValidateEmail(string? value) =>
        value is null || IsEmail(value.Trim()) ? ValidationResult.Success : new("Enter a valid email address.");

    public static bool IsToken(string? value) => value is { Length: >= 32 and <= TokenMaxLength }
        && value.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_' or '.' or '~');

    public static ValidationResult? ValidateToken(string? value) =>
        value is null || IsToken(value) ? ValidationResult.Success : new("Enter a valid URL-safe token.");

    public static string? ParseBearerToken(string? header) =>
        AuthenticationHeaderValue.TryParse(header, out var parsed)
        && string.Equals(parsed.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
        && IsToken(parsed.Parameter) ? parsed.Parameter : null;

    public static bool IsGoogleCallbackUri(string value) => Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || (uri.IsLoopback && uri.Scheme == Uri.UriSchemeHttp))
        && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0;

    public static GoogleIdentity? ParseGoogleIdentity(string? subject, string? email, string? name)
    {
        var normalizedEmail = email is null ? null : NormalizeEmail(email);
        return !string.IsNullOrWhiteSpace(subject) && subject.Length <= 255 && IsEmail(normalizedEmail)
            ? new(subject, normalizedEmail, name ?? "")
            : null;
    }

    public static string LimitDisplayName(string value)
    {
        if (value.Length <= DisplayNameMaxLength) return value;

        var end = char.IsHighSurrogate(value[DisplayNameMaxLength - 1])
            ? DisplayNameMaxLength - 1
            : DisplayNameMaxLength;
        return value[..end];
    }

    public static string NormalizeEmail(string value) => value.Trim().ToLowerInvariant();

    public static bool IsPublicImage([NotNullWhen(true)] string? value) =>
        value is not null && ((value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal)
            && !value.Contains('\\')) || (value.StartsWith("https://", StringComparison.Ordinal)
            && Uri.TryCreate(value, UriKind.Absolute, out var url) && url.UserInfo.Length == 0));

    public static ContactInfo? ParseContact(string? name, string? email, string? address, string? phone)
    {
        name = name?.Trim();
        email = email?.Trim();
        address = address?.Trim();
        phone = phone?.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address) || !IsEmail(email)) return null;

        return new(name, email, address, IsPhone(phone) ? phone : null);
    }

    private static bool IsPhone(string? value) => value is { Length: >= 3 and <= 16 }
        && value[0] == '+' && value[1] != '0' && value.Skip(1).All(char.IsAsciiDigit);
}
