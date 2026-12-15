namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar usuario.
public record UserUpdateDto(string Username, string Email, string PasswordHash, string State);
