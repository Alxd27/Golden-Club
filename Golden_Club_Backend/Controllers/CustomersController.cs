using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de clientes: datos de personas que reservan/consumen.
[ApiController]
[Route("api/[controller]")]
public class CustomersController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] // Lista clientes
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll() =>
        Ok(await db.Customers.AsNoTracking().Select(c => new CustomerDto(c.Id, c.UserId, c.FirstName, c.LastName, c.DocumentNumber, c.Phone, c.Email, c.State)).ToListAsync());

    [HttpGet("{id:int}")] // Obtiene cliente por id
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        var c = await db.Customers.FindAsync(id);
        return c is null ? NotFound() : Ok(new CustomerDto(c.Id, c.UserId, c.FirstName, c.LastName, c.DocumentNumber, c.Phone, c.Email, c.State));
    }

    [HttpPost] // Crea cliente
    public async Task<ActionResult<CustomerDto>> Create(CustomerCreateDto dto)
    {
        var c = new Customer { UserId = dto.UserId, FirstName = dto.FirstName, LastName = dto.LastName, DocumentNumber = dto.DocumentNumber, Phone = dto.Phone, Email = dto.Email, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        db.Customers.Add(c); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = c.Id }, new CustomerDto(c.Id, c.UserId, c.FirstName, c.LastName, c.DocumentNumber, c.Phone, c.Email, c.State));
    }

    [HttpPut("{id:int}")] // Actualiza cliente
    public async Task<IActionResult> Update(int id, CustomerUpdateDto dto)
    {
        var c = await db.Customers.FindAsync(id);
        if (c is null) return NotFound();
        c.UserId = dto.UserId; c.FirstName = dto.FirstName; c.LastName = dto.LastName; c.DocumentNumber = dto.DocumentNumber; c.Phone = dto.Phone; c.Email = dto.Email; c.State = dto.State; c.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")] // Borrado lógico de cliente
    public async Task<IActionResult> Delete(int id)
    {
        var c = await db.Customers.FindAsync(id);
        if (c is null) return NotFound();
        c.DeletedAt = DateTime.UtcNow; c.State = "inactive";
        await db.SaveChangesAsync();
        return NoContent();
    }
}
