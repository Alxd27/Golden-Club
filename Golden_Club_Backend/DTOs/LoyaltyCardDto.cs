namespace Golden_Club_Backend.DTOs;

// Salida: tarjeta de fidelización.
public record LoyaltyCardDto(int Id, int CustomerId, int LoyaltyLevelId, string CardNumber, DateOnly IssuedAt, string State);
