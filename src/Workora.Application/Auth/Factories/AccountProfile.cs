using Workora.Domain.Entities;
using Workora.Application.Auth.Validation;
using Workora.Application.Common.Validation;

namespace Workora.Application.Auth.Factories;

internal static class AccountProfile
{
    internal static User Create(string name, string email)
    {
        var names = LimitDisplayName(name.Trim())
            .Split(' ', 2, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return new()
        {
            FirstName = names[0],
            LastName = names.Length == 2 ? names[1] : "",
            Email = EmailAddressSchema.Normalize(email)
        };
    }

    internal static string DisplayName(User user) => LimitDisplayName($"{user.FirstName} {user.LastName}".Trim());

    private static string LimitDisplayName(string value)
    {
        const int maxLength = AuthValueSchemas.DisplayNameMaxLength;
        if (value.Length <= maxLength) return value;

        var end = char.IsHighSurrogate(value[maxLength - 1]) ? maxLength - 1 : maxLength;
        return value[..end];
    }
}
