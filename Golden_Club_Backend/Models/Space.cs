namespace Golden_Club_Backend.Models;

public class Space
{
    public int Id { get; set; }
    public int SpaceTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public int? Capacity { get; set; }
    public string State { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public SpaceType? SpaceType { get; set; }
    public ICollection<SpaceRate> SpaceRates { get; set; } = new List<SpaceRate>();
    public ICollection<SpaceBlock> SpaceBlocks { get; set; } = new List<SpaceBlock>();
    public ICollection<ReservationSpace> ReservationSpaces { get; set; } = new List<ReservationSpace>();
}