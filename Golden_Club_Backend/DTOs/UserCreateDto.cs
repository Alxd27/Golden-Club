namespace Golden_Club_Backend.DTOs;

// Entrada: crear usuario.
public record UserCreateDto(string Username, string Email, string PasswordHash, string State = "active");
