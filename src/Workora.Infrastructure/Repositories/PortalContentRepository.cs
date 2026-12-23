using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Workora.Application.Portal;
using Workora.Application.Repositories;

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
        var name = contact["Name"]?.Trim();
        var email = contact["Email"]?.Trim();
        var address = contact["Address"]?.Trim();
        var phone = contact["Phone"]?.Trim();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address)
            || email is null || !MailAddress.TryCreate(email, out var mailbox) || mailbox.Address != email
            || !mailbox.Host.Contains('.')) return null;

        if (phone is not null && (phone.Length is < 3 or > 16 || phone[0] != '+'
            || phone[1] == '0' || !phone.Skip(1).All(char.IsAsciiDigit)))
        {
            phone = null;
        }

        return new(name, email, address, phone);
    }
}
