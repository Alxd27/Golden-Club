namespace Golden_Club_Backend.DTOs;

// Entrada: crear cliente.
public record CustomerCreateDto(int? UserId, string FirstName, string LastName, string? DocumentNumber, string? Phone, string? Email, string State = "active");
