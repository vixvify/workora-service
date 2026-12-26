using Workora.Application.Content.Contracts;
using Workora.Application.Content.Errors;

namespace Workora.Application.Content.Validation;

internal static class ContentSchema
{
    internal static void ValidatePublication(PortalContent data)
    {
        if (!Valid(data.Plans, Plan, x => x.Id) || !Valid(data.Promotions, Promo, x => x.Id)
            || !Valid(data.Faq, Question, x => x.Id)
            || data.Contact is { } contact && (ContactSchema.Parse(contact) is not { } normalized
                || normalized.Phone != contact.Phone || normalized.Name.Length > 150 || normalized.Address.Length > 1000))
            throw ContentErrors.InvalidPublication();
    }

    internal static MembershipPlan[] ValidatePlans(MembershipPlan[] plans) =>
        Valid(plans, Plan, x => x.Id) ? plans : throw ContentErrors.InvalidConfiguration();

    internal static Promotion[] ValidatePromotions(Promotion[] promotions) =>
        Valid(promotions, Promo, x => x.Id) ? promotions : throw ContentErrors.InvalidConfiguration();

    internal static Faq[] ValidateFaq(Faq[] questions) =>
        Valid(questions, Question, x => x.Id) ? questions : throw ContentErrors.InvalidConfiguration();

    private static bool Text(string? text, int max) => !string.IsNullOrWhiteSpace(text) && text.Length <= max;

    private static bool Plan(MembershipPlan plan) => Text(plan.Name, 150) && plan.Description is { Length: <= 2000 }
        && plan.MonthlyPrice is >= 0 and <= 1000000 && plan.MeetingHours is >= 0 and <= 744
        && plan.DeskDays is null or (> 0 and <= 31);

    private static bool Promo(Promotion promo) => Text(promo.Title, 150) && Text(promo.Offer, 250)
        && promo.Description is { Length: <= 2000 } && promo.Terms is { Length: <= 30 }
        && promo.Terms.All(term => Text(term, 500));

    private static bool Question(Faq item) => Text(item.Question, 300) && Text(item.Answer, 3000);

    private static bool Valid<T>(T[]? items, Func<T, bool> valid, Func<T, string> id) where T : class =>
        items is { Length: <= 100 } && items.All(item => item is not null && Text(id(item), 128) && valid(item))
        && items.Select(id).Distinct().Count() == items.Length;
}
