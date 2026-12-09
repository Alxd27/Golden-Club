namespace Golden_Club_Backend.Models;

public class SpaceBlock
{
    public int Id { get; set; }
    public int SpaceId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string State { get; set; } = "active";
    public DateTime CreatedAt { get; set; }

    public Space? Space { get; set; }
}