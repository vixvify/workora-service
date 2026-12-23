using System.Diagnostics.CodeAnalysis;
using Workora.Application.Portal;

namespace Workora.Application.Validation;

public static class PortalValueSchemas
{
    public const double LatitudeLimit = 85;
    public const double LongitudeLimit = 180;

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

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address) || !EmailAddressSchema.IsValid(email))
            return null;

        return new(name, email, address, IsPhone(phone) ? phone : null);
    }

    private static bool IsPhone(string? value) => value is { Length: >= 3 and <= 16 }
        && value[0] == '+' && value[1] != '0' && value.Skip(1).All(char.IsAsciiDigit);
}
