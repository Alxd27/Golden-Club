namespace Golden_Club_Backend.Models;

public class Reservation
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int ReservationStatusId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public string? Notes { get; set; }
    public DateTime? CheckedInAt { get; set; }
    public DateTime? CheckedOutAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Customer? Customer { get; set; }
    public ReservationStatus? ReservationStatus { get; set; }
    public EventReservation? EventReservation { get; set; }
    public ICollection<ReservationSpace> ReservationSpaces { get; set; } = new List<ReservationSpace>();
    public ICollection<ReservationEquipment> ReservationEquipments { get; set; } = new List<ReservationEquipment>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}