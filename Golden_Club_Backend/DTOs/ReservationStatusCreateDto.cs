namespace Golden_Club_Backend.DTOs;

// Entrada: crear estado de reserva.
public record ReservationStatusCreateDto(string Name, string? Description, string State = "active");
