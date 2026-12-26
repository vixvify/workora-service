using Workora.Application.Content.Contracts;

namespace Workora.Application.Content.Repositories;

public interface IContentRepository
{
    Task<PortalContent> ReadAsync(CancellationToken ct);
    Task<bool> PublishAsync(Guid expectedRevision, PortalContent publication, CancellationToken ct);
}
