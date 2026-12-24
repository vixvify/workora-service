using Microsoft.Extensions.Configuration;
using Workora.Application.Content.Contracts;
using Workora.Application.Content.Repositories;
using Workora.Application.Content.Validation;

namespace Workora.Infrastructure.Repositories.Content;

public sealed class PortalContentRepository(IConfiguration configuration) : IPortalContentRepository
{
    public MembershipPlan[] GetMembershipPlans() =>
        configuration.GetSection("Portal:MembershipPlans").Get<MembershipPlan[]>() ?? [];

    public Promotion[] GetPromotions() => configuration.GetSection("Portal:Promotions").Get<Promotion[]>() ?? [];

    public Faq[] GetFaq() => configuration.GetSection("Portal:Faq").Get<Faq[]>() ?? [];

    public ContactInfo? GetContact()
    {
        var contact = configuration.GetSection("Portal:Contact");
        return ContactSchema.Parse(contact["Name"], contact["Email"], contact["Address"], contact["Phone"]);
    }
}
