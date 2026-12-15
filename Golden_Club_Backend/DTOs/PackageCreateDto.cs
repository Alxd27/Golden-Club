namespace Golden_Club_Backend.DTOs;

// Entrada: crear paquete.
public record PackageCreateDto(string Name, string? Description, int? DurationMinutes, decimal Price, string State = "active");
