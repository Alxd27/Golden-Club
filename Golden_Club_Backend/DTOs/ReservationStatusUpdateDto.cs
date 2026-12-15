namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar estado de reserva.
public record ReservationStatusUpdateDto(string Name, string? Description, string State);
