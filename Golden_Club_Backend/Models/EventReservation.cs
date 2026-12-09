namespace Golden_Club_Backend.Models;

public class EventReservation
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public int PackageId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateOnly EventDate { get; set; }
    public int ExpectedGuests { get; set; }
    public string? SpecialNotes { get; set; }
    public string State { get; set; } = "pending";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Reservation? Reservation { get; set; }
    public Package? Package { get; set; }
    public ICollection<EventGuest> EventGuests { get; set; } = new List<EventGuest>();
}