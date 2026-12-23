using Workora.Application.Portal;

namespace Workora.Application.Repositories;

public interface IPortalContentRepository
{
    MembershipPlan[] GetMembershipPlans();
    Promotion[] GetPromotions();
    Faq[] GetFaq();
    ContactInfo? GetContact();
}
