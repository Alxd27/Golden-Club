namespace Golden_Club_Backend.DTOs;

// Entrada: crear equipo.
public record EquipmentCreateDto(int EquipmentTypeId, string Code, string Name, string State = "available");
