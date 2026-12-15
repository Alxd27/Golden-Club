namespace Golden_Club_Backend.DTOs;

// Salida: invitado de evento.
public record EventGuestDto(int Id, int EventBookingId, string FirstName, string LastName, string? Phone, bool Attended);
