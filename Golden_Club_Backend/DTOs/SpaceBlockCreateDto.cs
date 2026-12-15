namespace Golden_Club_Backend.DTOs;

// Entrada: crear bloqueo.
public record SpaceBlockCreateDto(int SpaceId, DateTime StartAt, DateTime EndAt, string Reason, string State = "active");
