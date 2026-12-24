using System.ComponentModel.DataAnnotations;
using Workora.Domain.Enums;
using Workora.Application.Catalog.Contracts;

namespace Workora.Web.Schemas.Catalog;

public sealed class SpaceSearchRequest
{
    public string? Branch { get; init; }

    [CustomValidation(typeof(SpaceSearchRequest), nameof(ValidateType))]
    public string? Type { get; init; }

    [CustomValidation(typeof(AvailabilityRequest), nameof(AvailabilityRequest.ValidateDate))]
    public DateOnly? Date { get; init; }

    [Range(0, 23)]
    public int? Time { get; init; }

    [Range(1, 1000)]
    public int? People { get; init; }

    [Range(0, 1000000)]
    public int? MaxPrice { get; init; }

    public SpaceSearch? ToSearch()
    {
        Guid? branchId = null;
        if (Branch is not null)
        {
            if (!Guid.TryParse(Branch, out var parsed)) return null;
            branchId = parsed;
        }

        return new(branchId, ParseType(Type), Date, Time, People, MaxPrice);
    }

    public static ValidationResult? ValidateType(string? value) =>
        value is null || ParseType(value) is not null
            ? ValidationResult.Success : new("Space type must be desk, meeting, or office.");

    private static SpaceType? ParseType(string? type) => type switch
    {
        "desk" => SpaceType.HotDesk,
        "meeting" => SpaceType.MeetingRoom,
        "office" => SpaceType.PrivateOffice,
        _ => null
    };
}

public sealed class AvailabilityRequest
{
    [Required, CustomValidation(typeof(AvailabilityRequest), nameof(ValidateDate))]
    public DateOnly? Date { get; init; }

    public static ValidationResult? ValidateDate(DateOnly? value) =>
        value == DateOnly.MaxValue ? new("Date is outside the availability range.") : ValidationResult.Success;
}
