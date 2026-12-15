namespace Golden_Club_Backend.DTOs;

// Entrada: crear tarjeta.
public record LoyaltyCardCreateDto(int CustomerId, int LoyaltyLevelId, string CardNumber, DateOnly IssuedAt, string State = "active");
