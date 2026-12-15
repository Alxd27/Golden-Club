namespace Golden_Club_Backend.DTOs;

// Salida: compra.
public record PurchaseDto(int Id, int SupplierId, int UserId, DateTime PurchaseDate, string? InvoiceNumber, string State);
