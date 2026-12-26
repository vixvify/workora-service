namespace Workora.Domain.Entities;

public sealed class PortalPublication
{
    public int Id { get; init; }
    public Guid Revision { get; set; }
    public required string Content { get; set; }
}
