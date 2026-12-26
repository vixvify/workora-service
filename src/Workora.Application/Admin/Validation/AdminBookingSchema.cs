using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Errors;
using Workora.Application.Common.Validation;

namespace Workora.Application.Admin.Validation;

internal static class AdminBookingSchema
{
    internal static void Validate(AdminBookingQuery query)
    {
        AdminSearchSchema.Validate(query.Page, query.PageSize, query.Search);
        if (!Enum.IsDefined(query.Filter)
            || query.Date is { } date && (!ReservationTimeSchema.IsDate(date) || date == DateOnly.MinValue))
            throw AdminErrors.InvalidInput("Enter valid booking filters and page.");
    }
}
