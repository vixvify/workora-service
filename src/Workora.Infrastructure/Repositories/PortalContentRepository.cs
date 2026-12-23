using Microsoft.Extensions.Configuration;
using Workora.Application.Portal;
using Workora.Application.Repositories;
using Workora.Application.Validation;

namespace Workora.Infrastructure.Repositories;

public sealed class PortalContentRepository(IConfiguration configuration) : IPortalContentRepository
{
    public MembershipPlan[] GetMembershipPlans() =>
        configuration.GetSection("Portal:MembershipPlans").Get<MembershipPlan[]>() ?? [];

    public Promotion[] GetPromotions() => configuration.GetSection("Portal:Promotions").Get<Promotion[]>() ?? [];

    public Faq[] GetFaq() => configuration.GetSection("Portal:Faq").Get<Faq[]>() ?? [];

    public ContactInfo? GetContact()
    {
        var contact = configuration.GetSection("Portal:Contact");
        return PortalValueSchemas.ParseContact(contact["Name"], contact["Email"], contact["Address"], contact["Phone"]);
    }
}
