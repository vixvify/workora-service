using System.ComponentModel.DataAnnotations;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Validation;
using Workora.Application.Common.Validation;
using Workora.Web.Schemas.Common;

namespace Workora.Web.Schemas.Catalog;

public sealed class SpaceSearchRequest
{
    public string? Branch { get; init; }

    [CustomValidation(typeof(SpaceSearchRequest), nameof(ValidateType))]
    public string? Type { get; init; }

    [CustomValidation(typeof(ReservationRequestRules), nameof(ReservationRequestRules.ValidateDate))]
    public DateOnly? Date { get; init; }

    [Range(ReservationTimeSchema.FirstHour, ReservationTimeSchema.LastHour)]
    public int? Time { get; init; }

    [Range(ReservationTimeSchema.MinimumDuration, ReservationTimeSchema.MaximumDuration)]
    public int? DurationHours { get; init; }

    [Range(1, CatalogValueSchemas.MaximumPeople)]
    public int? People { get; init; }

    [Range(0, CatalogValueSchemas.MaximumSearchPrice)]
    public int? MaxPrice { get; init; }

    public SpaceSearch? ToSearch()
    {
        Guid? branchId = null;
        if (Branch is not null)
        {
            if (!Guid.TryParse(Branch, out var parsed)) return null;
            branchId = parsed;
        }

        return new(branchId, CatalogValueSchemas.ParseSpaceType(Type), Date, Time, People, MaxPrice, DurationHours);
    }

    public static ValidationResult? ValidateType(string? value) =>
        value is null || CatalogValueSchemas.ParseSpaceType(value) is not null
            ? ValidationResult.Success : new("Space type must be desk, meeting, or office.");
}

public sealed class AvailabilityRequest
{
    [Required, CustomValidation(typeof(ReservationRequestRules), nameof(ReservationRequestRules.ValidateDate))]
    public DateOnly? Date { get; init; }
}
