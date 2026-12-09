namespace Golden_Club_Backend.Models;

public class SpaceType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string State { get; set; } = "active";

    public ICollection<Space> Spaces { get; set; } = new List<Space>();
}