namespace Golden_Club_Backend.DTOs;

// Salida: espacio reservable.
public record SpaceDto(int Id, int SpaceTypeId, string Name, string? Location, int? Capacity, string State);
