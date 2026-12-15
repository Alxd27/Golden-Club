namespace Golden_Club_Backend.DTOs;

// Salida: tarifa de espacio.
public record SpaceRateDto(int Id, int SpaceId, short DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, decimal Price, DateOnly ValidFrom, DateOnly? ValidTo, string State);
