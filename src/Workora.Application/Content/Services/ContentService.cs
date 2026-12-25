using Workora.Application.Content.Contracts;
using Workora.Application.Content.Errors;
using Workora.Application.Content.Repositories;
using Workora.Application.Content.Validation;

namespace Workora.Application.Content.Services;

public sealed class ContentService(IContentRepository repository)
{
    public MembershipPlan[] GetMembershipPlans() => ContentSchema.ValidatePlans(repository.ListMembershipPlans());
    public Promotion[] GetPromotions() => ContentSchema.ValidatePromotions(repository.ListPromotions());
    public Faq[] GetFaq() => ContentSchema.ValidateFaq(repository.ListFaq());
    public ContactInfo GetContact() =>
        ContactSchema.Parse(repository.ReadContactSettings()) ?? throw ContentErrors.ContactUnavailable();
}
