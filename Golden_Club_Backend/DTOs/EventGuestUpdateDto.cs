namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar invitado.
public record EventGuestUpdateDto(string FirstName, string LastName, string? Phone, bool Attended);
