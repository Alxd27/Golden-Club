namespace Golden_Club_Backend.DTOs;

// Entrada: registrar movimiento de puntos.
public record LoyaltyMovementCreateDto(int LoyaltyCardId, int Points, string MovementType, string? Description);
