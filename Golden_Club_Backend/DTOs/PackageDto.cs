namespace Golden_Club_Backend.DTOs;

// Salida: paquete.
public record PackageDto(int Id, string Name, string? Description, int? DurationMinutes, decimal Price, string State);
