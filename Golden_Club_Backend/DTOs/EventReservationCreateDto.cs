namespace Golden_Club_Backend.DTOs;

// Entrada: crear reserva de evento.
public record EventReservationCreateDto(int ReservationId, int PackageId, string EventName, DateOnly EventDate, int ExpectedGuests, string? SpecialNotes, string State = "pending");
