using Workora.Application.Content.Contracts;
using Workora.Application.Content.Errors;
using Workora.Application.Content.Repositories;

namespace Workora.Application.Content.Services;

public sealed class PortalContentService(IPortalContentRepository repository)
{
    public MembershipPlan[] GetMembershipPlans() => repository.GetMembershipPlans();
    public Promotion[] GetPromotions() => repository.GetPromotions();
    public Faq[] GetFaq() => repository.GetFaq();
    public ContactInfo GetContact() => repository.GetContact() ?? throw ContentErrors.ContactUnavailable();
}
