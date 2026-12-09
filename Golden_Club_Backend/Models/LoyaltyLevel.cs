namespace Golden_Club_Backend.Models;

public class LoyaltyLevel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MinimumPoints { get; set; }
    public string? Description { get; set; }
    public string State { get; set; } = "active";

    public ICollection<LoyaltyCard> LoyaltyCards { get; set; } = new List<LoyaltyCard>();
}