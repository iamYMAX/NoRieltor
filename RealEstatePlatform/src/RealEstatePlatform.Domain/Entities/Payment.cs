namespace RealEstatePlatform.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    public long TelegramUserId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty; // e.g., "Subscription"
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
