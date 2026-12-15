namespace Golden_Club_Backend.DTOs;

// Entrada: crear proveedor.
public record SupplierCreateDto(string? TaxId, string CompanyName, string? Phone, string? Email, string? Address, string State = "active");
