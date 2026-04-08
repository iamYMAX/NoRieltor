using RealEstatePlatform.Domain.Enums;

namespace RealEstatePlatform.Domain.Entities;

public class Property
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public string PropertyType { get; set; } = string.Empty; // Added
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public PropertyStatus Status { get; set; } = PropertyStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Photo> Photos { get; set; } = new();
}
