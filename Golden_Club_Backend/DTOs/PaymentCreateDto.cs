namespace Golden_Club_Backend.DTOs;

// Entrada: registrar pago.
public record PaymentCreateDto(int? ReservationId, int? BarSaleId, int UserId, string PaymentMethod, decimal Amount, DateTime PaymentDate, string State = "completed", string? Reference = null, string? Notes = null);
