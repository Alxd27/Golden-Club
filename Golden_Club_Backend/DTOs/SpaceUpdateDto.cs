namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar espacio.
public record SpaceUpdateDto(int SpaceTypeId, string Name, string? Location, int? Capacity, string State);
