using Workora.Domain.Enums;

namespace Workora.Domain.Entities;

public sealed class User : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;
    public bool IsActive { get; set; } = true;

    public ICollection<Booking> Bookings { get; } = new List<Booking>();
}
