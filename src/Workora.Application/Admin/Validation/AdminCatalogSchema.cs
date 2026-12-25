using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Errors;
using Workora.Application.Catalog.Validation;

namespace Workora.Application.Admin.Validation;

internal static class AdminCatalogSchema
{
    internal static void Validate(BranchInput input)
    {
        if (!HasText(input.Name, 150) || !HasText(input.Address, 1000)
            || !Fits(input.District, 150) || !Fits(input.Transit, 250)
            || !Fits(input.Description, 4000) || !Fits(input.ImageAlt, 150))
            throw AdminErrors.InvalidInput("Enter a valid branch name, address, and description.");

        if (input.OpenTime.Second != 0 || input.CloseTime.Second != 0
            || input.OpenTime.Ticks % TimeSpan.TicksPerSecond != 0 || input.CloseTime.Ticks % TimeSpan.TicksPerSecond != 0
            || input.OpenTime >= input.CloseTime
            || (input.IsActive && (input.OpenTime.Hour + (input.OpenTime.Minute == 0 ? 0 : 1)) >= input.CloseTime.Hour))
            throw AdminErrors.InvalidInput("Branch hours must be in order and an active branch must offer at least one full booking hour.");

        if (input.Latitude.HasValue != input.Longitude.HasValue || (input.IsActive && input.Latitude is null)
            || (input.Latitude is { } latitude && (!double.IsFinite(latitude) || Math.Abs(latitude) > CatalogValueSchemas.LatitudeLimit))
            || (input.Longitude is { } longitude && (!double.IsFinite(longitude) || Math.Abs(longitude) > CatalogValueSchemas.LongitudeLimit)))
            throw AdminErrors.InvalidInput("Enter valid map coordinates for the branch.");
    }

    internal static void Validate(SpaceInput input)
    {
        if (input.BranchId == Guid.Empty || !HasText(input.Name, 150) || !Fits(input.Description, 4000)
            || !Fits(input.ImageAlt, 150) || !Enum.IsDefined(input.Type) || !Enum.IsDefined(input.Status)
            || input.Floor is < -20 or > 200 || input.Capacity is < 1 or > CatalogValueSchemas.MaximumPeople
            || input.HourlyRate is < 0 or > CatalogValueSchemas.MaximumSearchPrice
            || decimal.Round(input.HourlyRate, 2) != input.HourlyRate
            || input.Amenities is { } amenities && (amenities.Length > 30 || amenities.Any(value => !HasText(value, 80))))
            throw AdminErrors.InvalidInput("Enter a valid space, rate, capacity, and amenities.");
    }

    internal static DateTime RequireRevision(DateTime? updatedAt) =>
        updatedAt is { Kind: DateTimeKind.Utc } value ? value : throw AdminErrors.InvalidInput("The record revision is required.");

    private static bool HasText(string? value, int limit) => !string.IsNullOrWhiteSpace(value) && value.Length <= limit;
    private static bool Fits(string? value, int limit) => value is null || value.Length <= limit;
}
