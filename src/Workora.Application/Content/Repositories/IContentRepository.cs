using Workora.Application.Content.Contracts;

namespace Workora.Application.Content.Repositories;

public interface IContentRepository
{
    MembershipPlan[] ListMembershipPlans();
    Promotion[] ListPromotions();
    Faq[] ListFaq();
    ContactSettings ReadContactSettings();
}
