namespace Golden_Club_Backend.DTOs;

// Salida: pago.
public record PaymentDto(int Id, int? ReservationId, int? BarSaleId, int UserId, string PaymentMethod, decimal Amount, DateTime PaymentDate, string State, string? Reference, string? Notes);
