using Workora.Application.Content.Contracts;
using Workora.Application.Content.Errors;
using Workora.Application.Content.Repositories;
using Workora.Application.Content.Validation;

namespace Workora.Application.Content.Services;

public sealed class ContentService(IContentRepository repository)
{
    public async Task<PortalContent> GetAsync(CancellationToken ct)
    {
        var data = await repository.ReadAsync(ct);
        return data with { Contact = ContactSchema.Parse(data.Contact) };
    }

    public async Task<PortalContent> PublishAsync(PortalContent input, CancellationToken ct)
    {
        ContentSchema.ValidatePublication(input);
        var publication = input with { Revision = Guid.NewGuid(), Contact = ContactSchema.Parse(input.Contact) };
        if (!await repository.PublishAsync(input.Revision, publication, ct))
            throw ContentErrors.Changed();
        return publication;
    }

    public async Task<MembershipPlan[]> GetMembershipPlansAsync(CancellationToken ct) =>
        (await GetOfferAsync(ct)).Plans;

    internal async Task<(MembershipPlan[] Plans, Guid Revision)> GetOfferAsync(CancellationToken ct)
    {
        var content = await repository.ReadAsync(ct);
        return (ContentSchema.ValidatePlans(content.Plans), content.Revision);
    }

    public async Task<Promotion[]> GetPromotionsAsync(CancellationToken ct) =>
        ContentSchema.ValidatePromotions((await repository.ReadAsync(ct)).Promotions);

    public async Task<Faq[]> GetFaqAsync(CancellationToken ct) =>
        ContentSchema.ValidateFaq((await repository.ReadAsync(ct)).Faq);

    public async Task<ContactInfo> GetContactAsync(CancellationToken ct) =>
        (await GetAsync(ct)).Contact ?? throw ContentErrors.ContactUnavailable();
}
