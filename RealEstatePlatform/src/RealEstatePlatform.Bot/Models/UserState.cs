namespace RealEstatePlatform.Bot.Models;

public enum UserState
{
    Idle,
    AddingProperty_City,
    AddingProperty_Type,
    AddingProperty_Address,
    AddingProperty_Price,
    AddingProperty_Description,
    AddingProperty_Photos,
    AddingProperty_Phone,
    AddingProperty_Email,
    AddingProperty_OwnerName,
    AddingProperty_ConfirmConsent
}

public class UserContext
{
    public UserState State { get; set; } = UserState.Idle;
    public PropertyDraft Draft { get; set; } = new();
}

public class PropertyDraft
{
    public string? City { get; set; }
    public string? PropertyType { get; set; }
    public string? Address { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public List<string> PhotoFileIds { get; set; } = new();
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? OwnerName { get; set; }
}
