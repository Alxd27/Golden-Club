namespace Golden_Club_Backend.DTOs;

// Salida: detalle de venta de bar.
public record BarSaleDetailDto(int Id, int BarSaleId, int ProductId, decimal Quantity, decimal UnitPrice);
