using Workora.Domain.Enums;

namespace Workora.Domain.Entities;

public sealed class Space : BaseEntity
{
    public Guid BranchId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public SpaceType Type { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public decimal HourlyRate { get; set; }
    public string? ImageUrl { get; set; }
    public string? ImageAlt { get; set; }
    public string[] Amenities { get; set; } = [];
    public SpaceStatus Status { get; set; } = SpaceStatus.Active;

    public Branch Branch { get; set; } = null!;
    public ICollection<Booking> Bookings { get; } = new List<Booking>();
}
