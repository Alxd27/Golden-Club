namespace Golden_Club_Backend.Models;

public class Package
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public string State { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<PackageItem> PackageItems { get; set; } = new List<PackageItem>();
    public ICollection<EventReservation> EventReservations { get; set; } = new List<EventReservation>();
}