using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de pagos (reserva o venta bar).
[ApiController]
[Route("api/[controller]")]
public class PaymentsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAll() => // Lista pagos
        Ok(await db.Payments.AsNoTracking().Select(p => new PaymentDto(p.Id, p.ReservationId, p.BarSaleId, p.UserId, p.PaymentMethod, p.Amount, p.PaymentDate, p.State, p.Reference, p.Notes)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<PaymentDto>> GetById(int id) // Obtiene pago
    { var p = await db.Payments.FindAsync(id); return p is null ? NotFound() : Ok(new PaymentDto(p.Id, p.ReservationId, p.BarSaleId, p.UserId, p.PaymentMethod, p.Amount, p.PaymentDate, p.State, p.Reference, p.Notes)); }
    [HttpPost] public async Task<ActionResult<PaymentDto>> Create(PaymentCreateDto dto) // Registra pago
    { var p = new Payment { ReservationId = dto.ReservationId, BarSaleId = dto.BarSaleId, UserId = dto.UserId, PaymentMethod = dto.PaymentMethod, Amount = dto.Amount, PaymentDate = dto.PaymentDate, State = dto.State, Reference = dto.Reference, Notes = dto.Notes }; db.Payments.Add(p); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = p.Id }, new PaymentDto(p.Id, p.ReservationId, p.BarSaleId, p.UserId, p.PaymentMethod, p.Amount, p.PaymentDate, p.State, p.Reference, p.Notes)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, PaymentUpdateDto dto) // Actualiza pago
    { var p = await db.Payments.FindAsync(id); if (p is null) return NotFound(); p.ReservationId = dto.ReservationId; p.BarSaleId = dto.BarSaleId; p.UserId = dto.UserId; p.PaymentMethod = dto.PaymentMethod; p.Amount = dto.Amount; p.PaymentDate = dto.PaymentDate; p.State = dto.State; p.Reference = dto.Reference; p.Notes = dto.Notes; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina pago
    { var p = await db.Payments.FindAsync(id); if (p is null) return NotFound(); db.Payments.Remove(p); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de asignación usuario-rol (tabla puente).
[ApiController]
[Route("api/[controller]")]
public class UserRolesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<UserRoleDto>>> GetAll() => // Lista asignaciones
        Ok(await db.UserRoles.AsNoTracking().Select(x => new UserRoleDto(x.Id, x.UserId, x.RoleId)).ToListAsync());
    [HttpPost] public async Task<ActionResult<UserRoleDto>> Create(UserRoleCreateDto dto) // Asigna rol a usuario
    { var x = new UserRole { UserId = dto.UserId, RoleId = dto.RoleId }; db.UserRoles.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetAll), new { id = x.Id }, new UserRoleDto(x.Id, x.UserId, x.RoleId)); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Quita rol a usuario
    { var x = await db.UserRoles.FindAsync(id); if (x is null) return NotFound(); db.UserRoles.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}
