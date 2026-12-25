using Workora.Application.Content.Contracts;
using Workora.Application.Content.Errors;

namespace Workora.Application.Content.Validation;

internal static class ContentSchema
{
    internal static MembershipPlan[] ValidatePlans(MembershipPlan[] plans) =>
        ValidateItems(plans, plan => !string.IsNullOrWhiteSpace(plan.Id) && !string.IsNullOrWhiteSpace(plan.Name)
            && plan.Description is not null && plan.MonthlyPrice >= 0 && plan.MeetingHours >= 0 && plan.DeskDays is null or > 0);

    internal static Promotion[] ValidatePromotions(Promotion[] promotions) =>
        ValidateItems(promotions, promotion => !string.IsNullOrWhiteSpace(promotion.Id)
            && !string.IsNullOrWhiteSpace(promotion.Title) && !string.IsNullOrWhiteSpace(promotion.Offer)
            && promotion.Description is not null && promotion.Terms is not null && Array.TrueForAll(promotion.Terms, term => term is not null));

    internal static Faq[] ValidateFaq(Faq[] questions) =>
        ValidateItems(questions, faq => !string.IsNullOrWhiteSpace(faq.Id)
            && !string.IsNullOrWhiteSpace(faq.Question) && !string.IsNullOrWhiteSpace(faq.Answer));

    private static T[] ValidateItems<T>(T[] items, Predicate<T> isValid) where T : class
    {
        if (!Array.TrueForAll(items, item => item is not null && isValid(item)))
            throw ContentErrors.InvalidConfiguration();

        return items;
    }
}
