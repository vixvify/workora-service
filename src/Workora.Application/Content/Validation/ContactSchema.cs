using Workora.Application.Content.Contracts;
using Workora.Application.Common.Validation;

namespace Workora.Application.Content.Validation;

internal static class ContactSchema
{
    internal static ContactInfo? Parse(ContactInfo? settings)
    {
        if (settings is null) return null;
        var name = settings.Name?.Trim();
        var email = settings.Email?.Trim();
        var address = settings.Address?.Trim();
        var phone = settings.Phone?.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address) || !EmailAddressSchema.IsValid(email))
            return null;

        return new(name, email, address, IsPhone(phone) ? phone : null);
    }

    private static bool IsPhone(string? value) => value is { Length: >= 3 and <= 16 }
        && value[0] == '+' && value[1] != '0' && value.Skip(1).All(char.IsAsciiDigit);
}
