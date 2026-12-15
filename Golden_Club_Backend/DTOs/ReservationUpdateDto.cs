namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar reserva.
public record ReservationUpdateDto(int CustomerId, int ReservationStatusId, DateTime StartAt, DateTime EndAt, string? Notes, DateTime? CheckedInAt, DateTime? CheckedOutAt);
