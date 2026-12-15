namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar compra.
public record PurchaseUpdateDto(int SupplierId, int UserId, DateTime PurchaseDate, string? InvoiceNumber, string State);
