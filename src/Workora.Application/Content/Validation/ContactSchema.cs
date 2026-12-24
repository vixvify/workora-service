using Workora.Application.Content.Contracts;
using Workora.Application.Common.Validation;

namespace Workora.Application.Content.Validation;

public static class ContactSchema
{
    public static ContactInfo? Parse(string? name, string? email, string? address, string? phone)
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
