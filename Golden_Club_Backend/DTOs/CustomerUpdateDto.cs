namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar cliente.
public record CustomerUpdateDto(int? UserId, string FirstName, string LastName, string? DocumentNumber, string? Phone, string? Email, string State);
