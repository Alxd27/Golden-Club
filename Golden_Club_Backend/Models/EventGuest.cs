namespace Golden_Club_Backend.Models;

public class EventGuest
{
    public int Id { get; set; }
    public int EventBookingId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool Attended { get; set; }

    public EventReservation? EventBooking { get; set; }
}