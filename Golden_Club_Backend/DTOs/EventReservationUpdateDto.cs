namespace Golden_Club_Backend.DTOs;

// Entrada: actualizar reserva de evento.
public record EventReservationUpdateDto(int PackageId, string EventName, DateOnly EventDate, int ExpectedGuests, string? SpecialNotes, string State);
