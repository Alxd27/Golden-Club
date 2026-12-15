namespace Golden_Club_Backend.DTOs;

// Entrada: crear tipo de espacio.
public record SpaceTypeCreateDto(string Name, string? Description, string State = "active");
