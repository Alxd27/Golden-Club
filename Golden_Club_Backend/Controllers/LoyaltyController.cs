using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de niveles de fidelización.
[ApiController]
[Route("api/[controller]")]
public class LoyaltyLevelsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<LoyaltyLevelDto>>> GetAll() => // Lista niveles
        Ok(await db.LoyaltyLevels.AsNoTracking().Select(x => new LoyaltyLevelDto(x.Id, x.Name, x.MinimumPoints, x.Description, x.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<LoyaltyLevelDto>> GetById(int id) // Obtiene nivel
    { var x = await db.LoyaltyLevels.FindAsync(id); return x is null ? NotFound() : Ok(new LoyaltyLevelDto(x.Id, x.Name, x.MinimumPoints, x.Description, x.State)); }
    [HttpPost] public async Task<ActionResult<LoyaltyLevelDto>> Create(LoyaltyLevelCreateDto dto) // Crea nivel
    { var x = new LoyaltyLevel { Name = dto.Name, MinimumPoints = dto.MinimumPoints, Description = dto.Description, State = dto.State }; db.LoyaltyLevels.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = x.Id }, new LoyaltyLevelDto(x.Id, x.Name, x.MinimumPoints, x.Description, x.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, LoyaltyLevelUpdateDto dto) // Actualiza nivel
    { var x = await db.LoyaltyLevels.FindAsync(id); if (x is null) return NotFound(); x.Name = dto.Name; x.MinimumPoints = dto.MinimumPoints; x.Description = dto.Description; x.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina nivel
    { var x = await db.LoyaltyLevels.FindAsync(id); if (x is null) return NotFound(); db.LoyaltyLevels.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de tarjetas de fidelización.
[ApiController]
[Route("api/[controller]")]
public class LoyaltyCardsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<LoyaltyCardDto>>> GetAll() => // Lista tarjetas
        Ok(await db.LoyaltyCards.AsNoTracking().Select(c => new LoyaltyCardDto(c.Id, c.CustomerId, c.LoyaltyLevelId, c.CardNumber, c.IssuedAt, c.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<LoyaltyCardDto>> GetById(int id) // Obtiene tarjeta
    { var c = await db.LoyaltyCards.FindAsync(id); return c is null ? NotFound() : Ok(new LoyaltyCardDto(c.Id, c.CustomerId, c.LoyaltyLevelId, c.CardNumber, c.IssuedAt, c.State)); }
    [HttpPost] public async Task<ActionResult<LoyaltyCardDto>> Create(LoyaltyCardCreateDto dto) // Crea tarjeta
    { var c = new LoyaltyCard { CustomerId = dto.CustomerId, LoyaltyLevelId = dto.LoyaltyLevelId, CardNumber = dto.CardNumber, IssuedAt = dto.IssuedAt, State = dto.State }; db.LoyaltyCards.Add(c); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = c.Id }, new LoyaltyCardDto(c.Id, c.CustomerId, c.LoyaltyLevelId, c.CardNumber, c.IssuedAt, c.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, LoyaltyCardUpdateDto dto) // Actualiza tarjeta
    { var c = await db.LoyaltyCards.FindAsync(id); if (c is null) return NotFound(); c.CustomerId = dto.CustomerId; c.LoyaltyLevelId = dto.LoyaltyLevelId; c.CardNumber = dto.CardNumber; c.IssuedAt = dto.IssuedAt; c.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina tarjeta
    { var c = await db.LoyaltyCards.FindAsync(id); if (c is null) return NotFound(); db.LoyaltyCards.Remove(c); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de movimientos de puntos.
[ApiController]
[Route("api/[controller]")]
public class LoyaltyMovementsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<LoyaltyMovementDto>>> GetAll() => // Lista movimientos
        Ok(await db.LoyaltyMovements.AsNoTracking().Select(m => new LoyaltyMovementDto(m.Id, m.LoyaltyCardId, m.Points, m.MovementType, m.Description, m.CreatedAt)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<LoyaltyMovementDto>> GetById(int id) // Obtiene movimiento
    { var m = await db.LoyaltyMovements.FindAsync(id); return m is null ? NotFound() : Ok(new LoyaltyMovementDto(m.Id, m.LoyaltyCardId, m.Points, m.MovementType, m.Description, m.CreatedAt)); }
    [HttpPost] public async Task<ActionResult<LoyaltyMovementDto>> Create(LoyaltyMovementCreateDto dto) // Registra movimiento
    { var m = new LoyaltyMovement { LoyaltyCardId = dto.LoyaltyCardId, Points = dto.Points, MovementType = dto.MovementType, Description = dto.Description, CreatedAt = DateTime.UtcNow }; db.LoyaltyMovements.Add(m); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = m.Id }, new LoyaltyMovementDto(m.Id, m.LoyaltyCardId, m.Points, m.MovementType, m.Description, m.CreatedAt)); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina movimiento
    { var m = await db.LoyaltyMovements.FindAsync(id); if (m is null) return NotFound(); db.LoyaltyMovements.Remove(m); await db.SaveChangesAsync(); return NoContent(); }
}
