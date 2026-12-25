using System.Diagnostics.CodeAnalysis;
using Workora.Domain.Enums;

namespace Workora.Application.Catalog.Validation;

public static class CatalogValueSchemas
{
    public const double LatitudeLimit = 85;
    public const double LongitudeLimit = 180;
    public const int MaximumPeople = 1000;
    public const int MaximumSearchPrice = 1000000;

    public static SpaceType? ParseSpaceType(string? value) => value switch
    {
        "desk" => SpaceType.HotDesk,
        "meeting" => SpaceType.MeetingRoom,
        "office" => SpaceType.PrivateOffice,
        _ => null
    };

    public static bool IsPublicImage([NotNullWhen(true)] string? value) =>
        value is not null && ((value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal)
            && !value.Contains('\\')) || (value.StartsWith("https://", StringComparison.Ordinal)
            && Uri.TryCreate(value, UriKind.Absolute, out var url) && url.UserInfo.Length == 0));
}
