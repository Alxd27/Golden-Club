namespace Golden_Club_Backend.DTOs;

// Entrada: crear espacio.
public record SpaceCreateDto(int SpaceTypeId, string Name, string? Location, int? Capacity, string State = "active");
