using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de ventas del bar.
[ApiController]
[Route("api/[controller]")]
public class BarSalesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<BarSaleDto>>> GetAll() => // Lista ventas
        Ok(await db.BarSales.AsNoTracking().Select(s => new BarSaleDto(s.Id, s.CustomerId, s.UserId, s.SaleAt, s.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<BarSaleDto>> GetById(int id) // Obtiene venta
    { var s = await db.BarSales.FindAsync(id); return s is null ? NotFound() : Ok(new BarSaleDto(s.Id, s.CustomerId, s.UserId, s.SaleAt, s.State)); }
    [HttpPost] public async Task<ActionResult<BarSaleDto>> Create(BarSaleCreateDto dto) // Crea venta
    { var s = new BarSale { CustomerId = dto.CustomerId, UserId = dto.UserId, SaleAt = dto.SaleAt, State = dto.State, CreatedAt = DateTime.UtcNow }; db.BarSales.Add(s); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = s.Id }, new BarSaleDto(s.Id, s.CustomerId, s.UserId, s.SaleAt, s.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, BarSaleUpdateDto dto) // Actualiza venta
    { var s = await db.BarSales.FindAsync(id); if (s is null) return NotFound(); s.CustomerId = dto.CustomerId; s.UserId = dto.UserId; s.SaleAt = dto.SaleAt; s.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina venta
    { var s = await db.BarSales.FindAsync(id); if (s is null) return NotFound(); db.BarSales.Remove(s); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de detalles (líneas) de una venta de bar.
[ApiController]
[Route("api/[controller]")]
public class BarSaleDetailsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<BarSaleDetailDto>>> GetAll() => // Lista detalles
        Ok(await db.BarSaleDetails.AsNoTracking().Select(d => new BarSaleDetailDto(d.Id, d.BarSaleId, d.ProductId, d.Quantity, d.UnitPrice)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<BarSaleDetailDto>> GetById(int id) // Obtiene detalle
    { var d = await db.BarSaleDetails.FindAsync(id); return d is null ? NotFound() : Ok(new BarSaleDetailDto(d.Id, d.BarSaleId, d.ProductId, d.Quantity, d.UnitPrice)); }
    [HttpPost] public async Task<ActionResult<BarSaleDetailDto>> Create(BarSaleDetailCreateDto dto) // Crea detalle
    { var d = new BarSaleDetail { BarSaleId = dto.BarSaleId, ProductId = dto.ProductId, Quantity = dto.Quantity, UnitPrice = dto.UnitPrice }; db.BarSaleDetails.Add(d); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = d.Id }, new BarSaleDetailDto(d.Id, d.BarSaleId, d.ProductId, d.Quantity, d.UnitPrice)); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina detalle
    { var d = await db.BarSaleDetails.FindAsync(id); if (d is null) return NotFound(); db.BarSaleDetails.Remove(d); await db.SaveChangesAsync(); return NoContent(); }
}
