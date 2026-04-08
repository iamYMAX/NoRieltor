namespace RealEstatePlatform.Domain.Entities;

public class Photo
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string Url { get; set; } = string.Empty;
}
