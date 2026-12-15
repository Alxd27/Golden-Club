namespace Golden_Club_Backend.DTOs;

// Entrada: crear rol.
public record RoleCreateDto(string Name, string? Description, string State = "active");
