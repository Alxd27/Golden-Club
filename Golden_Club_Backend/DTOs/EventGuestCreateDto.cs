namespace Golden_Club_Backend.DTOs;

// Entrada: crear invitado.
public record EventGuestCreateDto(int EventBookingId, string FirstName, string LastName, string? Phone, bool Attended = false);
