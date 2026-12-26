using System.ComponentModel.DataAnnotations;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Common.Validation;
using Workora.Web.Schemas.Common;

namespace Workora.Web.Schemas.Bookings;

public sealed class CreateBookingRequest
{
    [Required]
    public Guid? SpaceId { get; init; }

    [Required, CustomValidation(typeof(ReservationRequestRules), nameof(ReservationRequestRules.ValidateDate))]
    public DateOnly? Date { get; init; }

    [Required, Range(ReservationTimeSchema.FirstHour, ReservationTimeSchema.LastHour)]
    public int? StartHour { get; init; }

    [Range(ReservationTimeSchema.MinimumDuration, ReservationTimeSchema.MaximumDuration)]
    public int DurationHours { get; init; } = ReservationTimeSchema.MinimumDuration;

    public decimal? ExpectedTotal { get; init; }

    public BookingRequest ToBookingRequest() => new(SpaceId!.Value, Date!.Value, StartHour!.Value, DurationHours, ExpectedTotal);
}
