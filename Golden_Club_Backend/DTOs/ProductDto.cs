namespace Golden_Club_Backend.DTOs;

// Salida: producto.
public record ProductDto(int Id, int ProductCategoryId, string Code, string Name, string? Description, string Unit, decimal Stock, decimal SalePrice, string State);
