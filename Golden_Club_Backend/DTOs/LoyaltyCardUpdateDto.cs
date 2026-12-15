namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar tarjeta.
public record LoyaltyCardUpdateDto(int CustomerId, int LoyaltyLevelId, string CardNumber, DateOnly IssuedAt, string State);
