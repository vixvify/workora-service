using Microsoft.Extensions.Configuration;
using Workora.Application.Content.Contracts;
using Workora.Application.Content.Repositories;

namespace Workora.Infrastructure.Repositories.Content;

internal sealed class ContentRepository(IConfiguration configuration) : IContentRepository
{
    public MembershipPlan[] ListMembershipPlans() =>
        configuration.GetSection("Portal:MembershipPlans").Get<MembershipPlan[]>() ?? [];

    public Promotion[] ListPromotions() => configuration.GetSection("Portal:Promotions").Get<Promotion[]>() ?? [];

    public Faq[] ListFaq() => configuration.GetSection("Portal:Faq").Get<Faq[]>() ?? [];

    public ContactSettings ReadContactSettings()
    {
        var contact = configuration.GetSection("Portal:Contact");
        return new(contact["Name"], contact["Email"], contact["Address"], contact["Phone"]);
    }
}
