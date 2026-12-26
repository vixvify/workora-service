namespace Workora.Application.Content.Contracts;

public sealed record PortalContent(Guid Revision, MembershipPlan[] Plans, Promotion[] Promotions, Faq[] Faq,
    ContactInfo? Contact);
