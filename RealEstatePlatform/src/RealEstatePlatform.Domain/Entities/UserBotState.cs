namespace RealEstatePlatform.Domain.Entities;

public class UserBotState
{
    public int Id { get; set; }
    public long TelegramId { get; set; }
    public string State { get; set; } = "Idle";
    public string? DraftJson { get; set; } // JSON serialized PropertyDraft
}
