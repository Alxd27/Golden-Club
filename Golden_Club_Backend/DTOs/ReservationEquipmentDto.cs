namespace Golden_Club_Backend.DTOs;

// Salida: equipo asignado a reserva.
public record ReservationEquipmentDto(int Id, int ReservationId, int EquipmentId, int Quantity, decimal UnitPrice);
