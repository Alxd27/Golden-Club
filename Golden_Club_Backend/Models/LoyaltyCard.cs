namespace Golden_Club_Backend.Models;

public class LoyaltyCard
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int LoyaltyLevelId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public DateOnly IssuedAt { get; set; }
    public string State { get; set; } = "active";

    public Customer? Customer { get; set; }
    public LoyaltyLevel? LoyaltyLevel { get; set; }
    public ICollection<LoyaltyMovement> LoyaltyMovements { get; set; } = new List<LoyaltyMovement>();
}