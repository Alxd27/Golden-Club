namespace Golden_Club_Backend.DTOs;

// Entrada: crear detalle de compra.
public record PurchaseDetailCreateDto(int PurchaseId, int ProductId, decimal Quantity, decimal UnitCost);
