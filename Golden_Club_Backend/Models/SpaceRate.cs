namespace Golden_Club_Backend.Models;

public class SpaceRate
{
    public int Id { get; set; }
    public int SpaceId { get; set; }
    public short DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal Price { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public string State { get; set; } = "active";

    public Space? Space { get; set; }
}