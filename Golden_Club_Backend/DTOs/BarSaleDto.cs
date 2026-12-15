namespace Golden_Club_Backend.DTOs;

// Salida: venta de bar.
public record BarSaleDto(int Id, int? CustomerId, int UserId, DateTime SaleAt, string State);
