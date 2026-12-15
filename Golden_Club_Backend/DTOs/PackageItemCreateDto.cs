namespace Golden_Club_Backend.DTOs;

// Entrada: crear item de paquete.
public record PackageItemCreateDto(int PackageId, string Name, string? Description, decimal Quantity, string? Unit);
