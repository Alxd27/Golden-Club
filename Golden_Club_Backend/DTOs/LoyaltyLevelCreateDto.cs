namespace Golden_Club_Backend.DTOs;

// Entrada: crear nivel de fidelización.
public record LoyaltyLevelCreateDto(string Name, int MinimumPoints, string? Description, string State = "active");
