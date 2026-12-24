using System.Diagnostics.CodeAnalysis;

namespace Workora.Application.Catalog.Validation;

public static class CatalogValueSchemas
{
    public const double LatitudeLimit = 85;
    public const double LongitudeLimit = 180;

    public static bool IsPublicImage([NotNullWhen(true)] string? value) =>
        value is not null && ((value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal)
            && !value.Contains('\\')) || (value.StartsWith("https://", StringComparison.Ordinal)
            && Uri.TryCreate(value, UriKind.Absolute, out var url) && url.UserInfo.Length == 0));
}
