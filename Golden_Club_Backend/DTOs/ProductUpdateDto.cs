namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar producto.
public record ProductUpdateDto(int ProductCategoryId, string Code, string Name, string? Description, string Unit, decimal Stock, decimal SalePrice, string State);
