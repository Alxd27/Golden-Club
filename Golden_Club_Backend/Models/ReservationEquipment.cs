namespace Golden_Club_Backend.Models;

public class ReservationEquipment
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public int EquipmentId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Reservation? Reservation { get; set; }
    public Equipment? Equipment { get; set; }
}