namespace Golden_Club_Backend.DTOs;

// Salida: datos de cliente.
public record CustomerDto(int Id, int? UserId, string FirstName, string LastName, string? DocumentNumber, string? Phone, string? Email, string State);
