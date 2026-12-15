namespace Golden_Club_Backend.DTOs;

// Salida: item de paquete.
public record PackageItemDto(int Id, int PackageId, string Name, string? Description, decimal Quantity, string? Unit);
