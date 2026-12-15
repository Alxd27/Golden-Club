namespace Golden_Club_Backend.DTOs;

// Entrada: crear tipo de equipamiento.
public record EquipmentTypeCreateDto(string Name, string? Description, string State = "active");
