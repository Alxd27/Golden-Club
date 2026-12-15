namespace Golden_Club_Backend.DTOs;

// Entrada: asignar espacio a reserva.
public record ReservationSpaceCreateDto(int ReservationId, int SpaceId, decimal UnitPrice);
