namespace Workora.Application.Bookings.Errors;

public interface IBookingConflicts
{
    bool IsOverlappingBooking(Exception error);
    bool IsStaleUpdate(Exception error);
}
