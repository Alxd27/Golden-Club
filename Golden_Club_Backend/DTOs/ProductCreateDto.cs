namespace Golden_Club_Backend.DTOs;

// Entrada: crear producto.
public record ProductCreateDto(int ProductCategoryId, string Code, string Name, string? Description, string Unit, decimal Stock, decimal SalePrice, string State = "active");
