namespace Golden_Club_Backend.DTOs;

// Entrada: asignar equipo a reserva.
public record ReservationEquipmentCreateDto(int ReservationId, int EquipmentId, int Quantity, decimal UnitPrice);
