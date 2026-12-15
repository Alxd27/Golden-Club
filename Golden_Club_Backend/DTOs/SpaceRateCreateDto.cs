namespace Golden_Club_Backend.DTOs;

// Entrada: crear tarifa.
public record SpaceRateCreateDto(int SpaceId, short DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, decimal Price, DateOnly ValidFrom, DateOnly? ValidTo, string State = "active");
