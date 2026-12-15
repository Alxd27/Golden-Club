using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de usuarios: gestiona cuentas del sistema.
[ApiController]
[Route("api/[controller]")]
public class UsersController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] // Lista todos los usuarios
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll() =>
        Ok(await db.Users.AsNoTracking().Select(u => new UserDto(u.Id, u.Username, u.Email, u.State, u.CreatedAt)).ToListAsync());

    [HttpGet("{id:int}")] // Obtiene un usuario por id
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var u = await db.Users.FindAsync(id);
        return u is null ? NotFound() : Ok(new UserDto(u.Id, u.Username, u.Email, u.State, u.CreatedAt));
    }

    [HttpPost] // Crea un usuario nuevo
    public async Task<ActionResult<UserDto>> Create(UserCreateDto dto)
    {
        var u = new User { Username = dto.Username, Email = dto.Email, PasswordHash = dto.PasswordHash, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        db.Users.Add(u);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = u.Id }, new UserDto(u.Id, u.Username, u.Email, u.State, u.CreatedAt));
    }

    [HttpPut("{id:int}")] // Actualiza datos del usuario
    public async Task<IActionResult> Update(int id, UserUpdateDto dto)
    {
        var u = await db.Users.FindAsync(id);
        if (u is null) return NotFound();
        u.Username = dto.Username; u.Email = dto.Email; u.PasswordHash = dto.PasswordHash; u.State = dto.State; u.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")] // Borrado lógico (marca DeletedAt)
    public async Task<IActionResult> Delete(int id)
    {
        var u = await db.Users.FindAsync(id);
        if (u is null) return NotFound();
        u.DeletedAt = DateTime.UtcNow; u.State = "inactive";
        await db.SaveChangesAsync();
        return NoContent();
    }
}
