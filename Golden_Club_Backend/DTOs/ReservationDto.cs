namespace Golden_Club_Backend.DTOs;

// Salida: reserva.
public record ReservationDto(int Id, int CustomerId, int ReservationStatusId, DateTime StartAt, DateTime EndAt, string? Notes, DateTime? CheckedInAt, DateTime? CheckedOutAt);
