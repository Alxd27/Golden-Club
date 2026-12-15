namespace Golden_Club_Backend.DTOs;

// Entrada: crear categoría.
public record ProductCategoryCreateDto(string Name, string? Description, string State = "active");
