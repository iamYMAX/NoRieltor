using RealEstatePlatform.Domain.Enums;

namespace RealEstatePlatform.Domain.Entities;

public class Lead
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public long TelegramUserId { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Property? Property { get; set; }
}
