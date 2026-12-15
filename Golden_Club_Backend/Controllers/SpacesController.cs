using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de espacios físicos reservables.
[ApiController]
[Route("api/[controller]")]
public class SpacesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<SpaceDto>>> GetAll() => // Lista espacios
        Ok(await db.Spaces.AsNoTracking().Select(s => new SpaceDto(s.Id, s.SpaceTypeId, s.Name, s.Location, s.Capacity, s.State)).ToListAsync());

    [HttpGet("{id:int}")] public async Task<ActionResult<SpaceDto>> GetById(int id) // Obtiene espacio
    { var s = await db.Spaces.FindAsync(id); return s is null ? NotFound() : Ok(new SpaceDto(s.Id, s.SpaceTypeId, s.Name, s.Location, s.Capacity, s.State)); }

    [HttpPost] public async Task<ActionResult<SpaceDto>> Create(SpaceCreateDto dto) // Crea espacio
    { var s = new Space { SpaceTypeId = dto.SpaceTypeId, Name = dto.Name, Location = dto.Location, Capacity = dto.Capacity, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }; db.Spaces.Add(s); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = s.Id }, new SpaceDto(s.Id, s.SpaceTypeId, s.Name, s.Location, s.Capacity, s.State)); }

    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, SpaceUpdateDto dto) // Actualiza espacio
    { var s = await db.Spaces.FindAsync(id); if (s is null) return NotFound(); s.SpaceTypeId = dto.SpaceTypeId; s.Name = dto.Name; s.Location = dto.Location; s.Capacity = dto.Capacity; s.State = dto.State; s.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }

    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Borrado lógico
    { var s = await db.Spaces.FindAsync(id); if (s is null) return NotFound(); s.DeletedAt = DateTime.UtcNow; s.State = "inactive"; await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de tarifas por espacio/horario.
[ApiController]
[Route("api/[controller]")]
public class SpaceRatesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<SpaceRateDto>>> GetAll() => // Lista tarifas
        Ok(await db.SpaceRates.AsNoTracking().Select(r => new SpaceRateDto(r.Id, r.SpaceId, r.DayOfWeek, r.StartTime, r.EndTime, r.Price, r.ValidFrom, r.ValidTo, r.State)).ToListAsync());

    [HttpGet("{id:int}")] public async Task<ActionResult<SpaceRateDto>> GetById(int id) // Obtiene tarifa
    { var r = await db.SpaceRates.FindAsync(id); return r is null ? NotFound() : Ok(new SpaceRateDto(r.Id, r.SpaceId, r.DayOfWeek, r.StartTime, r.EndTime, r.Price, r.ValidFrom, r.ValidTo, r.State)); }

    [HttpPost] public async Task<ActionResult<SpaceRateDto>> Create(SpaceRateCreateDto dto) // Crea tarifa
    { var r = new SpaceRate { SpaceId = dto.SpaceId, DayOfWeek = dto.DayOfWeek, StartTime = dto.StartTime, EndTime = dto.EndTime, Price = dto.Price, ValidFrom = dto.ValidFrom, ValidTo = dto.ValidTo, State = dto.State }; db.SpaceRates.Add(r); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = r.Id }, new SpaceRateDto(r.Id, r.SpaceId, r.DayOfWeek, r.StartTime, r.EndTime, r.Price, r.ValidFrom, r.ValidTo, r.State)); }

    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, SpaceRateUpdateDto dto) // Actualiza tarifa
    { var r = await db.SpaceRates.FindAsync(id); if (r is null) return NotFound(); r.SpaceId = dto.SpaceId; r.DayOfWeek = dto.DayOfWeek; r.StartTime = dto.StartTime; r.EndTime = dto.EndTime; r.Price = dto.Price; r.ValidFrom = dto.ValidFrom; r.ValidTo = dto.ValidTo; r.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }

    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina tarifa
    { var r = await db.SpaceRates.FindAsync(id); if (r is null) return NotFound(); db.SpaceRates.Remove(r); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de bloqueos de espacios (mantenimiento/eventos internos).
[ApiController]
[Route("api/[controller]")]
public class SpaceBlocksController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<SpaceBlockDto>>> GetAll() => // Lista bloqueos
        Ok(await db.SpaceBlocks.AsNoTracking().Select(b => new SpaceBlockDto(b.Id, b.SpaceId, b.StartAt, b.EndAt, b.Reason, b.State)).ToListAsync());

    [HttpGet("{id:int}")] public async Task<ActionResult<SpaceBlockDto>> GetById(int id) // Obtiene bloqueo
    { var b = await db.SpaceBlocks.FindAsync(id); return b is null ? NotFound() : Ok(new SpaceBlockDto(b.Id, b.SpaceId, b.StartAt, b.EndAt, b.Reason, b.State)); }

    [HttpPost] public async Task<ActionResult<SpaceBlockDto>> Create(SpaceBlockCreateDto dto) // Crea bloqueo
    { var b = new SpaceBlock { SpaceId = dto.SpaceId, StartAt = dto.StartAt, EndAt = dto.EndAt, Reason = dto.Reason, State = dto.State, CreatedAt = DateTime.UtcNow }; db.SpaceBlocks.Add(b); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = b.Id }, new SpaceBlockDto(b.Id, b.SpaceId, b.StartAt, b.EndAt, b.Reason, b.State)); }

    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, SpaceBlockUpdateDto dto) // Actualiza bloqueo
    { var b = await db.SpaceBlocks.FindAsync(id); if (b is null) return NotFound(); b.SpaceId = dto.SpaceId; b.StartAt = dto.StartAt; b.EndAt = dto.EndAt; b.Reason = dto.Reason; b.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }

    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina bloqueo
    { var b = await db.SpaceBlocks.FindAsync(id); if (b is null) return NotFound(); db.SpaceBlocks.Remove(b); await db.SaveChangesAsync(); return NoContent(); }
}
