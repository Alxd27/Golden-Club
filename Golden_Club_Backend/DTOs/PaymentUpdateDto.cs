namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar pago.
public record PaymentUpdateDto(int? ReservationId, int? BarSaleId, int UserId, string PaymentMethod, decimal Amount, DateTime PaymentDate, string State, string? Reference, string? Notes);
