using Workora.Domain.Entities;
using Workora.Domain.Enums;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Scheduling;
using Workora.Application.Catalog.Validation;
using Workora.Application.Common.Pricing;

namespace Workora.Application.Catalog.Factories;

internal static class CatalogResponseFactory
{
    internal static BranchResponse ToBranch(Branch branch) => new(branch.Id, branch.Name, branch.District ?? "",
        branch.Transit ?? "", branch.Address, branch.Description ?? "", Image(branch.ImageUrl, "lounge"),
        branch.ImageAlt ?? branch.Name, HourlyBookingSchedule.OpeningHour(branch), branch.CloseTime.Hour,
        [branch.Latitude!.Value, branch.Longitude!.Value]);

    internal static SpaceResponse ToSpace(Space space, int? matchingStartHour = null)
    {
        var (type, image) = space.Type switch
        {
            SpaceType.HotDesk => ("desk", "shared-desk"),
            SpaceType.MeetingRoom => ("meeting", "meeting-room"),
            SpaceType.PrivateOffice => ("office", "private-office"),
            _ => throw new InvalidOperationException("Unsupported space type.")
        };

        return new(space.Id, space.Name, type, space.BranchId, space.Description ?? "",
            Image(space.ImageUrl, image), space.ImageAlt ?? space.Name, space.Capacity,
            SpacePricing.HourlyAmount(space.HourlyRate), space.Amenities, matchingStartHour);
    }

    private static string Image(string? image, string fallback) =>
        CatalogValueSchemas.IsPublicImage(image) ? image : $"/images/workora/{fallback}.webp";
}
