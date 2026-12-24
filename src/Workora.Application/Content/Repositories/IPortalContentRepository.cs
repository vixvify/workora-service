using Workora.Application.Content.Contracts;

namespace Workora.Application.Content.Repositories;

public interface IPortalContentRepository
{
    MembershipPlan[] GetMembershipPlans();
    Promotion[] GetPromotions();
    Faq[] GetFaq();
    ContactInfo? GetContact();
}
