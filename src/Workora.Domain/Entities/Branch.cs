namespace Workora.Domain.Entities;

public sealed class Branch : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Address { get; set; }
    public string? ImageUrl { get; set; }
    public string? ImageAlt { get; set; }
    public string? District { get; set; }
    public string? Transit { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Space> Spaces { get; } = new List<Space>();
}
