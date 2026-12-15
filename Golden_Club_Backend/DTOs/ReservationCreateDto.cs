namespace Golden_Club_Backend.DTOs;

// Entrada: crear reserva.
public record ReservationCreateDto(int CustomerId, int ReservationStatusId, DateTime StartAt, DateTime EndAt, string? Notes);
