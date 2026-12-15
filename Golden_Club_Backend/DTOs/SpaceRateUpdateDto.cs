namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar tarifa.
public record SpaceRateUpdateDto(int SpaceId, short DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, decimal Price, DateOnly ValidFrom, DateOnly? ValidTo, string State);
