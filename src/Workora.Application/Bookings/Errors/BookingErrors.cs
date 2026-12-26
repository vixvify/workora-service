using Workora.Application.Common.Errors;

namespace Workora.Application.Bookings.Errors;

internal static class BookingErrors
{
    internal static ModuleException NotFound() =>
        new(ErrorKind.NotFound, "BOOKING_NOT_FOUND", "Booking was not found.");

    internal static ModuleException InvalidTime() =>
        new(ErrorKind.InvalidInput, "INVALID_BOOKING_TIME", "The selected time is outside the available booking hours.");

    internal static ModuleException InvalidPage() =>
        new(ErrorKind.InvalidInput, "VALIDATION_ERROR", "Enter a valid page and page size.");

    internal static ModuleException QuoteChanged() =>
        new(ErrorKind.Conflict, "QUOTE_CHANGED", "Review the updated price and membership balance.");

    internal static ModuleException SlotUnavailable() =>
        new(ErrorKind.Conflict, "SLOT_UNAVAILABLE", "The selected time is no longer available.");

    internal static ModuleException CannotCancel() =>
        new(ErrorKind.Conflict, "CANNOT_CANCEL", "This booking can no longer be cancelled.");
}
