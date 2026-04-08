using RealEstatePlatform.Domain.Enums;

namespace RealEstatePlatform.Domain.Entities;

public class Booking
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public long TelegramUserId { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Property? Property { get; set; }
}
