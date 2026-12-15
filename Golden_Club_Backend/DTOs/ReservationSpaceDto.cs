namespace Golden_Club_Backend.DTOs;

// Salida: espacio asignado a reserva.
public record ReservationSpaceDto(int Id, int ReservationId, int SpaceId, decimal UnitPrice);
