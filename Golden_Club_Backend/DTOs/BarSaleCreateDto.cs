namespace Golden_Club_Backend.DTOs;

// Entrada: crear venta de bar.
public record BarSaleCreateDto(int? CustomerId, int UserId, DateTime SaleAt, string State = "completed");
