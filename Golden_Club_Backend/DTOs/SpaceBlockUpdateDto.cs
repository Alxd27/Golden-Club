namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar bloqueo.
public record SpaceBlockUpdateDto(int SpaceId, DateTime StartAt, DateTime EndAt, string Reason, string State);
