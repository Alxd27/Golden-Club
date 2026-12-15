namespace Golden_Club_Backend.DTOs;

// Salida: reserva de evento.
public record EventReservationDto(int Id, int ReservationId, int PackageId, string EventName, DateOnly EventDate, int ExpectedGuests, string? SpecialNotes, string State);
