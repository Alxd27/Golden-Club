namespace Golden_Club_Backend.DTOs;

// Salida: detalle de compra.
public record PurchaseDetailDto(int Id, int PurchaseId, int ProductId, decimal Quantity, decimal UnitCost);
