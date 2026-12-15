namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar venta de bar.
public record BarSaleUpdateDto(int? CustomerId, int UserId, DateTime SaleAt, string State);
