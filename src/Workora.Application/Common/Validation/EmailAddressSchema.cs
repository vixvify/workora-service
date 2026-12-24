using System.Diagnostics.CodeAnalysis;
using System.Net.Mail;

namespace Workora.Application.Common.Validation;

public static class EmailAddressSchema
{
    public const int MaxLength = 254;

    public static bool IsValid([NotNullWhen(true)] string? value) =>
        value is { Length: <= MaxLength } && MailAddress.TryCreate(value, out var address)
        && address.Address == value && address.Host.Contains('.');

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
