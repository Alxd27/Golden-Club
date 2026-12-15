namespace Golden_Club_Backend.DTOs;

// Entrada: crear compra.
public record PurchaseCreateDto(int SupplierId, int UserId, DateTime PurchaseDate, string? InvoiceNumber, string State = "registered");
