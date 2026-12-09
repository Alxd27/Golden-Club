namespace Golden_Club_Backend.Models;

public class ReservationSpace
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public int SpaceId { get; set; }
    public decimal UnitPrice { get; set; }

    public Reservation? Reservation { get; set; }
    public Space? Space { get; set; }
}