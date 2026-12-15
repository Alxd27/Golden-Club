namespace Golden_Club_Backend.DTOs;

// Salida: proveedor.
public record SupplierDto(int Id, string? TaxId, string CompanyName, string? Phone, string? Email, string? Address, string State);
