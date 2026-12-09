namespace Golden_Club_Backend.Models;

public class EquipmentType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string State { get; set; } = "active";

    public ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
}