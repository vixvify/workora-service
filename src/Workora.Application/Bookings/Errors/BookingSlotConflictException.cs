namespace Workora.Application.Bookings.Errors;

public sealed class BookingSlotConflictException(Exception innerException)
    : Exception("The booking overlaps an existing reservation.", innerException);
