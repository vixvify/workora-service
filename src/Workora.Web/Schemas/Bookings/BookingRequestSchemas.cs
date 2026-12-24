using System.ComponentModel.DataAnnotations;
using Workora.Web.Schemas.Catalog;

namespace Workora.Web.Schemas.Bookings;

public sealed class CreateBookingRequest
{
    [Required]
    public Guid? SpaceId { get; init; }

    [Required, CustomValidation(typeof(AvailabilityRequest), nameof(AvailabilityRequest.ValidateDate))]
    public DateOnly? Date { get; init; }

    [Required, Range(0, 23)]
    public int? StartHour { get; init; }

    [Range(1, 24)]
    public int DurationHours { get; init; } = 1;
}

public sealed class BookingHistoryQuery
{
    [Range(1, 100000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
