namespace Workora.Application.Common.Pricing;

internal static class SpacePricing
{
    internal const decimal MaximumBookingAmount = 99_999_999.99m;

    internal static int HourlyAmount(decimal rate) => (int)decimal.Ceiling(rate);
}
