using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de tipos de espacio (ej. cancha, salón).
[ApiController]
[Route("api/[controller]")]
public class SpaceTypesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<SpaceTypeDto>>> GetAll() => // Lista tipos
        Ok(await db.SpaceTypes.AsNoTracking().Select(x => new SpaceTypeDto(x.Id, x.Name, x.Description, x.State)).ToListAsync());

    [HttpGet("{id:int}")] public async Task<ActionResult<SpaceTypeDto>> GetById(int id) // Obtiene por id
    { var x = await db.SpaceTypes.FindAsync(id); return x is null ? NotFound() : Ok(new SpaceTypeDto(x.Id, x.Name, x.Description, x.State)); }

    [HttpPost] public async Task<ActionResult<SpaceTypeDto>> Create(SpaceTypeCreateDto dto) // Crea tipo
    { var x = new SpaceType { Name = dto.Name, Description = dto.Description, State = dto.State }; db.SpaceTypes.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = x.Id }, new SpaceTypeDto(x.Id, x.Name, x.Description, x.State)); }

    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, SpaceTypeUpdateDto dto) // Actualiza tipo
    { var x = await db.SpaceTypes.FindAsync(id); if (x is null) return NotFound(); x.Name = dto.Name; x.Description = dto.Description; x.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }

    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina tipo
    { var x = await db.SpaceTypes.FindAsync(id); if (x is null) return NotFound(); db.SpaceTypes.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}
