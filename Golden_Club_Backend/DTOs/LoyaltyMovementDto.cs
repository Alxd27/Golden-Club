namespace Golden_Club_Backend.DTOs;

// Salida: movimiento de puntos.
public record LoyaltyMovementDto(int Id, int LoyaltyCardId, int Points, string MovementType, string? Description, DateTime CreatedAt);
