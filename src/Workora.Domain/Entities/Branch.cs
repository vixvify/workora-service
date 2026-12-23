namespace Workora.Domain.Entities;

public sealed class Branch : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Address { get; set; }
    public string? ImageUrl { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Space> Spaces { get; } = new List<Space>();
}
