namespace Golden_Club_Backend.DTOs;

// Entrada: crear detalle de venta.
public record BarSaleDetailCreateDto(int BarSaleId, int ProductId, decimal Quantity, decimal UnitPrice);
