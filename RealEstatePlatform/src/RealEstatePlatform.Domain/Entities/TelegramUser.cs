namespace RealEstatePlatform.Domain.Entities;

public class TelegramUser
{
    public int Id { get; set; }
    public long TelegramId { get; set; }
    public string? Username { get; set; }
    public DateTime? SubscriptionUntil { get; set; }
}
