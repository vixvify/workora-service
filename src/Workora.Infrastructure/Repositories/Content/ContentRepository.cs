using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Workora.Application.Content.Contracts;
using Workora.Application.Content.Repositories;
using Workora.Infrastructure.Data;

namespace Workora.Infrastructure.Repositories.Content;

internal sealed class ContentRepository(ApplicationDbContext db, IConfiguration configuration) : IContentRepository
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<PortalContent> ReadAsync(CancellationToken ct)
    {
        var row = await db.Publications.AsNoTracking().SingleOrDefaultAsync(ct);
        if (row is not null) return JsonSerializer.Deserialize<PortalContent>(row.Content, Json)!;

        var settings = configuration.GetSection("Portal");
        var contact = settings.GetSection("Contact");
        return new(Guid.Empty, settings.GetSection("MembershipPlans").Get<MembershipPlan[]>() ?? [],
            settings.GetSection("Promotions").Get<Promotion[]>() ?? [], settings.GetSection("Faq").Get<Faq[]>() ?? [],
            new(contact["Name"] ?? "", contact["Email"] ?? "", contact["Address"] ?? "", contact["Phone"]));
    }

    public async Task<bool> PublishAsync(Guid expectedRevision, PortalContent publication, CancellationToken ct)
    {
        var content = JsonSerializer.Serialize(publication, Json);
        if (expectedRevision == Guid.Empty)
            return await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO portal_publications (id, revision, content)
                VALUES (1, {publication.Revision}, {content}::jsonb) ON CONFLICT DO NOTHING
                """, ct) == 1;

        return await db.Publications.Where(x => x.Revision == expectedRevision)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.Content, content)
                .SetProperty(x => x.Revision, publication.Revision), ct) == 1;
    }
}
