using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de estados de reserva (pendiente, confirmada, etc.).
[ApiController]
[Route("api/[controller]")]
public class ReservationStatusesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<ReservationStatusDto>>> GetAll() => // Lista estados
        Ok(await db.ReservationStatuses.AsNoTracking().Select(x => new ReservationStatusDto(x.Id, x.Name, x.Description, x.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ReservationStatusDto>> GetById(int id) // Obtiene estado
    { var x = await db.ReservationStatuses.FindAsync(id); return x is null ? NotFound() : Ok(new ReservationStatusDto(x.Id, x.Name, x.Description, x.State)); }
    [HttpPost] public async Task<ActionResult<ReservationStatusDto>> Create(ReservationStatusCreateDto dto) // Crea estado
    { var x = new ReservationStatus { Name = dto.Name, Description = dto.Description, State = dto.State }; db.ReservationStatuses.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = x.Id }, new ReservationStatusDto(x.Id, x.Name, x.Description, x.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, ReservationStatusUpdateDto dto) // Actualiza estado
    { var x = await db.ReservationStatuses.FindAsync(id); if (x is null) return NotFound(); x.Name = dto.Name; x.Description = dto.Description; x.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina estado
    { var x = await db.ReservationStatuses.FindAsync(id); if (x is null) return NotFound(); db.ReservationStatuses.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de reservas principales.
[ApiController]
[Route("api/[controller]")]
public class ReservationsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<ReservationDto>>> GetAll() => // Lista reservas
        Ok(await db.Reservations.AsNoTracking().Select(r => new ReservationDto(r.Id, r.CustomerId, r.ReservationStatusId, r.StartAt, r.EndAt, r.Notes, r.CheckedInAt, r.CheckedOutAt)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ReservationDto>> GetById(int id) // Obtiene reserva
    { var r = await db.Reservations.FindAsync(id); return r is null ? NotFound() : Ok(new ReservationDto(r.Id, r.CustomerId, r.ReservationStatusId, r.StartAt, r.EndAt, r.Notes, r.CheckedInAt, r.CheckedOutAt)); }
    [HttpPost] public async Task<ActionResult<ReservationDto>> Create(ReservationCreateDto dto) // Crea reserva
    { var r = new Reservation { CustomerId = dto.CustomerId, ReservationStatusId = dto.ReservationStatusId, StartAt = dto.StartAt, EndAt = dto.EndAt, Notes = dto.Notes, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }; db.Reservations.Add(r); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = r.Id }, new ReservationDto(r.Id, r.CustomerId, r.ReservationStatusId, r.StartAt, r.EndAt, r.Notes, r.CheckedInAt, r.CheckedOutAt)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, ReservationUpdateDto dto) // Actualiza reserva
    { var r = await db.Reservations.FindAsync(id); if (r is null) return NotFound(); r.CustomerId = dto.CustomerId; r.ReservationStatusId = dto.ReservationStatusId; r.StartAt = dto.StartAt; r.EndAt = dto.EndAt; r.Notes = dto.Notes; r.CheckedInAt = dto.CheckedInAt; r.CheckedOutAt = dto.CheckedOutAt; r.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Borrado lógico
    { var r = await db.Reservations.FindAsync(id); if (r is null) return NotFound(); r.DeletedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de espacios asignados a una reserva.
[ApiController]
[Route("api/[controller]")]
public class ReservationSpacesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<ReservationSpaceDto>>> GetAll() => // Lista asignaciones
        Ok(await db.ReservationSpaces.AsNoTracking().Select(x => new ReservationSpaceDto(x.Id, x.ReservationId, x.SpaceId, x.UnitPrice)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ReservationSpaceDto>> GetById(int id) // Obtiene asignación
    { var x = await db.ReservationSpaces.FindAsync(id); return x is null ? NotFound() : Ok(new ReservationSpaceDto(x.Id, x.ReservationId, x.SpaceId, x.UnitPrice)); }
    [HttpPost] public async Task<ActionResult<ReservationSpaceDto>> Create(ReservationSpaceCreateDto dto) // Asigna espacio
    { var x = new ReservationSpace { ReservationId = dto.ReservationId, SpaceId = dto.SpaceId, UnitPrice = dto.UnitPrice }; db.ReservationSpaces.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = x.Id }, new ReservationSpaceDto(x.Id, x.ReservationId, x.SpaceId, x.UnitPrice)); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Quita asignación
    { var x = await db.ReservationSpaces.FindAsync(id); if (x is null) return NotFound(); db.ReservationSpaces.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}
