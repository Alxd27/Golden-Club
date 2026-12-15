namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar paquete.
public record PackageUpdateDto(string Name, string? Description, int? DurationMinutes, decimal Price, string State);
