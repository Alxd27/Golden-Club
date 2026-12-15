using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de tipos de equipamiento.
[ApiController]
[Route("api/[controller]")]
public class EquipmentTypesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<EquipmentTypeDto>>> GetAll() => // Lista tipos
        Ok(await db.EquipmentTypes.AsNoTracking().Select(x => new EquipmentTypeDto(x.Id, x.Name, x.Description, x.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<EquipmentTypeDto>> GetById(int id) // Obtiene tipo
    { var x = await db.EquipmentTypes.FindAsync(id); return x is null ? NotFound() : Ok(new EquipmentTypeDto(x.Id, x.Name, x.Description, x.State)); }
    [HttpPost] public async Task<ActionResult<EquipmentTypeDto>> Create(EquipmentTypeCreateDto dto) // Crea tipo
    { var x = new EquipmentType { Name = dto.Name, Description = dto.Description, State = dto.State }; db.EquipmentTypes.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = x.Id }, new EquipmentTypeDto(x.Id, x.Name, x.Description, x.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, EquipmentTypeUpdateDto dto) // Actualiza tipo
    { var x = await db.EquipmentTypes.FindAsync(id); if (x is null) return NotFound(); x.Name = dto.Name; x.Description = dto.Description; x.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina tipo
    { var x = await db.EquipmentTypes.FindAsync(id); if (x is null) return NotFound(); db.EquipmentTypes.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de equipos disponibles.
[ApiController]
[Route("api/[controller]")]
public class EquipmentsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<EquipmentDto>>> GetAll() => // Lista equipos
        Ok(await db.Equipments.AsNoTracking().Select(e => new EquipmentDto(e.Id, e.EquipmentTypeId, e.Code, e.Name, e.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<EquipmentDto>> GetById(int id) // Obtiene equipo
    { var e = await db.Equipments.FindAsync(id); return e is null ? NotFound() : Ok(new EquipmentDto(e.Id, e.EquipmentTypeId, e.Code, e.Name, e.State)); }
    [HttpPost] public async Task<ActionResult<EquipmentDto>> Create(EquipmentCreateDto dto) // Crea equipo
    { var e = new Equipment { EquipmentTypeId = dto.EquipmentTypeId, Code = dto.Code, Name = dto.Name, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }; db.Equipments.Add(e); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = e.Id }, new EquipmentDto(e.Id, e.EquipmentTypeId, e.Code, e.Name, e.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, EquipmentUpdateDto dto) // Actualiza equipo
    { var e = await db.Equipments.FindAsync(id); if (e is null) return NotFound(); e.EquipmentTypeId = dto.EquipmentTypeId; e.Code = dto.Code; e.Name = dto.Name; e.State = dto.State; e.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Borrado lógico
    { var e = await db.Equipments.FindAsync(id); if (e is null) return NotFound(); e.DeletedAt = DateTime.UtcNow; e.State = "inactive"; await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de equipos asignados a reservas.
[ApiController]
[Route("api/[controller]")]
public class ReservationEquipmentsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<ReservationEquipmentDto>>> GetAll() => // Lista asignaciones
        Ok(await db.ReservationEquipments.AsNoTracking().Select(x => new ReservationEquipmentDto(x.Id, x.ReservationId, x.EquipmentId, x.Quantity, x.UnitPrice)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ReservationEquipmentDto>> GetById(int id) // Obtiene asignación
    { var x = await db.ReservationEquipments.FindAsync(id); return x is null ? NotFound() : Ok(new ReservationEquipmentDto(x.Id, x.ReservationId, x.EquipmentId, x.Quantity, x.UnitPrice)); }
    [HttpPost] public async Task<ActionResult<ReservationEquipmentDto>> Create(ReservationEquipmentCreateDto dto) // Asigna equipo
    { var x = new ReservationEquipment { ReservationId = dto.ReservationId, EquipmentId = dto.EquipmentId, Quantity = dto.Quantity, UnitPrice = dto.UnitPrice }; db.ReservationEquipments.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = x.Id }, new ReservationEquipmentDto(x.Id, x.ReservationId, x.EquipmentId, x.Quantity, x.UnitPrice)); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Quita equipo
    { var x = await db.ReservationEquipments.FindAsync(id); if (x is null) return NotFound(); db.ReservationEquipments.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}
