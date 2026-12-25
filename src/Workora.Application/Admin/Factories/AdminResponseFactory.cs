using System.Globalization;
using Workora.Application.Admin.Contracts;
using Workora.Application.Catalog.Validation;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Application.Admin.Factories;

internal static class AdminResponseFactory
{
    internal static AdminBranch FromBranch(Branch branch) => new(branch.Id, branch.Name, branch.Address, branch.District,
        branch.Transit, branch.Description, branch.Latitude, branch.Longitude,
        branch.OpenTime.ToString("HH:mm", CultureInfo.InvariantCulture), branch.CloseTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        branch.IsActive, ValidImage(branch.ImageUrl), branch.ImageAlt, Revision(branch.UpdatedAt));

    internal static AdminSpace FromSpace(Space space) => new(space.Id, space.BranchId, space.Branch.Name, space.Name,
        space.Description, space.Type.ToString(), space.Floor, space.Capacity, space.HourlyRate, space.Amenities,
        space.Status.ToString(), ValidImage(space.ImageUrl), space.ImageAlt, Revision(space.UpdatedAt));

    internal static AdminBooking FromBooking(AdminBookingRecord booking, DateTime now) =>
        new(booking.Id, booking.BookingNumber, booking.BranchName, booking.SpaceName, booking.CustomerEmail,
            booking.StartAt, booking.EndAt, booking.TotalAmount, DisplayStatus(booking, now).ToString());

    private static BookingStatus DisplayStatus(AdminBookingRecord booking, DateTime now) => booking.Status switch
    {
        BookingStatus.Confirmed when booking.EndAt <= now => BookingStatus.Completed,
        BookingStatus.PendingPayment when booking.ExpiresAt <= now => BookingStatus.Expired,
        _ => booking.Status
    };

    private static string? ValidImage(string? url) => CatalogValueSchemas.IsPublicImage(url) ? url : null;

    private static DateTime Revision(DateTime value) => new(value.Ticks - value.Ticks % 10, value.Kind);
}
