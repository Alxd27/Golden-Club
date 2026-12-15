namespace Golden_Club_Backend.DTOs;

// Salida: datos públicos del usuario.
public record UserDto(int Id, string Username, string Email, string State, DateTime CreatedAt);
