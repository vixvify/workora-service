using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Errors;
using Workora.Application.Common.Validation;

namespace Workora.Application.Catalog.Validation;

internal static class SpaceSearchSchema
{
    internal static void ValidateSearch(SpaceSearch search)
    {
        ValidateDate(search.Date);
        if ((search.Type is { } type && !Enum.IsDefined(type))
            || (search.Time is { } hour && !ReservationTimeSchema.IsStartHour(hour))
            || (search.DurationHours is { } duration && !ReservationTimeSchema.IsDuration(duration))
            || search.People is < 1 or > CatalogValueSchemas.MaximumPeople
            || search.MaxPrice is < 0 or > CatalogValueSchemas.MaximumSearchPrice)
            throw CatalogErrors.InvalidSearch();
    }

    internal static void ValidateDate(DateOnly? date)
    {
        if (date is { } value && !ReservationTimeSchema.IsDate(value))
            throw CatalogErrors.InvalidSearch();
    }
}
