using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de roles: define permisos/perfiles del sistema.
[ApiController]
[Route("api/[controller]")]
public class RolesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] // Lista roles
    public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll() =>
        Ok(await db.Roles.AsNoTracking().Select(r => new RoleDto(r.Id, r.Name, r.Description, r.State)).ToListAsync());

    [HttpGet("{id:int}")] // Obtiene rol por id
    public async Task<ActionResult<RoleDto>> GetById(int id)
    {
        var r = await db.Roles.FindAsync(id);
        return r is null ? NotFound() : Ok(new RoleDto(r.Id, r.Name, r.Description, r.State));
    }

    [HttpPost] // Crea rol
    public async Task<ActionResult<RoleDto>> Create(RoleCreateDto dto)
    {
        var r = new Role { Name = dto.Name, Description = dto.Description, State = dto.State };
        db.Roles.Add(r); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = r.Id }, new RoleDto(r.Id, r.Name, r.Description, r.State));
    }

    [HttpPut("{id:int}")] // Actualiza rol
    public async Task<IActionResult> Update(int id, RoleUpdateDto dto)
    {
        var r = await db.Roles.FindAsync(id);
        if (r is null) return NotFound();
        r.Name = dto.Name; r.Description = dto.Description; r.State = dto.State;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")] // Elimina rol
    public async Task<IActionResult> Delete(int id)
    {
        var r = await db.Roles.FindAsync(id);
        if (r is null) return NotFound();
        db.Roles.Remove(r); await db.SaveChangesAsync();
        return NoContent();
    }
}
