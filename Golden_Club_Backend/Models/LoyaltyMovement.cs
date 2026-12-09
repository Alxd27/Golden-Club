namespace Golden_Club_Backend.Models;

public class LoyaltyMovement
{
    public int Id { get; set; }
    public int LoyaltyCardId { get; set; }
    public int Points { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public LoyaltyCard? LoyaltyCard { get; set; }
}