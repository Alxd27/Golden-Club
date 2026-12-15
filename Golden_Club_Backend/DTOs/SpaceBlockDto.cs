namespace Golden_Club_Backend.DTOs;

// Salida: bloqueo de espacio.
public record SpaceBlockDto(int Id, int SpaceId, DateTime StartAt, DateTime EndAt, string Reason, string State);
