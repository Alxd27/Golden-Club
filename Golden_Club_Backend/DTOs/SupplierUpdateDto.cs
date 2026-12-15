namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar proveedor.
public record SupplierUpdateDto(string? TaxId, string CompanyName, string? Phone, string? Email, string? Address, string State);
