namespace Golden_Club_Backend.Models;

public class Equipment
{
    public int Id { get; set; }
    public int EquipmentTypeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = "available";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public EquipmentType? EquipmentType { get; set; }
    public ICollection<ReservationEquipment> ReservationEquipments { get; set; } = new List<ReservationEquipment>();
}