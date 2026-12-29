using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Errors;
using Workora.Application.Catalog.Scheduling;
using Workora.Application.Catalog.Validation;

namespace Workora.Application.Admin.Validation;

internal static class AdminCatalogSchema
{
    internal static void Validate(BranchInput input)
    {
        if (!HasText(input.Name, 150) || !HasText(input.Address, 1000)
            || !Fits(input.District, 150) || !Fits(input.Transit, 250)
            || !Fits(input.Description, 4000) || !Fits(input.ImageAlt, 150))
            throw AdminErrors.InvalidBranch();

        if (input.OpenTime.Ticks % TimeSpan.TicksPerMinute != 0 || input.CloseTime.Ticks % TimeSpan.TicksPerMinute != 0
            || input.OpenTime >= input.CloseTime
            || (input.IsActive && !HourlyBookingSchedule.HasFullHour(input.OpenTime, input.CloseTime)))
            throw AdminErrors.InvalidHours();

        if (input.Latitude.HasValue != input.Longitude.HasValue || (input.IsActive && input.Latitude is null)
            || (input.Latitude is { } latitude && (!double.IsFinite(latitude) || Math.Abs(latitude) > CatalogValueSchemas.LatitudeLimit))
            || (input.Longitude is { } longitude && (!double.IsFinite(longitude) || Math.Abs(longitude) > CatalogValueSchemas.LongitudeLimit)))
            throw AdminErrors.InvalidCoordinates();
    }

    internal static void Validate(SpaceInput input)
    {
        if (input.BranchId == Guid.Empty || !HasText(input.Name, 150) || !Fits(input.Description, 4000)
            || !Fits(input.ImageAlt, 150) || !Enum.IsDefined(input.Type) || !Enum.IsDefined(input.Status)
            || input.Floor is < -20 or > 200 || input.Capacity is < 1 or > CatalogValueSchemas.MaximumPeople
            || input.HourlyRate is < 0 or > CatalogValueSchemas.MaximumSearchPrice
            || decimal.Round(input.HourlyRate, 2) != input.HourlyRate
            || input.Amenities is { } amenities && (amenities.Length > 30 || amenities.Any(value => !HasText(value, 80))))
            throw AdminErrors.InvalidSpace();
    }

    internal static void ValidateBranchAssignment(Guid? id, Guid currentBranchId, Guid requestedBranchId)
    {
        if (id.HasValue && currentBranchId != requestedBranchId) throw AdminErrors.BranchChange();
    }

    internal static DateTime? CheckRevision(Guid? id, DateTime? submitted, DateTime actual)
    {
        if (id is null) return null;
        if (submitted is not { Kind: DateTimeKind.Utc } revision) throw AdminErrors.MissingRevision();
        return revision == actual ? revision : throw AdminErrors.Changed();
    }

    private static bool HasText(string? value, int limit) => !string.IsNullOrWhiteSpace(value) && value.Length <= limit;
    private static bool Fits(string? value, int limit) => value is null || value.Length <= limit;
}
