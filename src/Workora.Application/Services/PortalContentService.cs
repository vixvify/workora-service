using Workora.Application.Repositories;

namespace Workora.Application.Services;

public sealed class PortalContentService(IPortalContentRepository repository)
{
    public Portal.MembershipPlan[] GetMembershipPlans() => repository.GetMembershipPlans();
    public Portal.Promotion[] GetPromotions() => repository.GetPromotions();
    public Portal.Faq[] GetFaq() => repository.GetFaq();
    public Portal.ContactInfo? GetContact() => repository.GetContact();
}
