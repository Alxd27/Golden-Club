namespace Golden_Club_Backend.DTOs;

// Salida: nivel de fidelización.
public record LoyaltyLevelDto(int Id, string Name, int MinimumPoints, string? Description, string State);
