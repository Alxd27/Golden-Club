namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar nivel.
public record LoyaltyLevelUpdateDto(string Name, int MinimumPoints, string? Description, string State);
