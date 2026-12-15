using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de compras a proveedores.
[ApiController]
[Route("api/[controller]")]
public class PurchasesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<PurchaseDto>>> GetAll() => // Lista compras
        Ok(await db.Purchases.AsNoTracking().Select(p => new PurchaseDto(p.Id, p.SupplierId, p.UserId, p.PurchaseDate, p.InvoiceNumber, p.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<PurchaseDto>> GetById(int id) // Obtiene compra
    { var p = await db.Purchases.FindAsync(id); return p is null ? NotFound() : Ok(new PurchaseDto(p.Id, p.SupplierId, p.UserId, p.PurchaseDate, p.InvoiceNumber, p.State)); }
    [HttpPost] public async Task<ActionResult<PurchaseDto>> Create(PurchaseCreateDto dto) // Crea compra
    { var p = new Purchase { SupplierId = dto.SupplierId, UserId = dto.UserId, PurchaseDate = dto.PurchaseDate, InvoiceNumber = dto.InvoiceNumber, State = dto.State, CreatedAt = DateTime.UtcNow }; db.Purchases.Add(p); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = p.Id }, new PurchaseDto(p.Id, p.SupplierId, p.UserId, p.PurchaseDate, p.InvoiceNumber, p.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, PurchaseUpdateDto dto) // Actualiza compra
    { var p = await db.Purchases.FindAsync(id); if (p is null) return NotFound(); p.SupplierId = dto.SupplierId; p.UserId = dto.UserId; p.PurchaseDate = dto.PurchaseDate; p.InvoiceNumber = dto.InvoiceNumber; p.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina compra
    { var p = await db.Purchases.FindAsync(id); if (p is null) return NotFound(); db.Purchases.Remove(p); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de detalles (líneas) de una compra.
[ApiController]
[Route("api/[controller]")]
public class PurchaseDetailsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<PurchaseDetailDto>>> GetAll() => // Lista detalles
        Ok(await db.PurchaseDetails.AsNoTracking().Select(d => new PurchaseDetailDto(d.Id, d.PurchaseId, d.ProductId, d.Quantity, d.UnitCost)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<PurchaseDetailDto>> GetById(int id) // Obtiene detalle
    { var d = await db.PurchaseDetails.FindAsync(id); return d is null ? NotFound() : Ok(new PurchaseDetailDto(d.Id, d.PurchaseId, d.ProductId, d.Quantity, d.UnitCost)); }
    [HttpPost] public async Task<ActionResult<PurchaseDetailDto>> Create(PurchaseDetailCreateDto dto) // Crea detalle
    { var d = new PurchaseDetail { PurchaseId = dto.PurchaseId, ProductId = dto.ProductId, Quantity = dto.Quantity, UnitCost = dto.UnitCost }; db.PurchaseDetails.Add(d); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = d.Id }, new PurchaseDetailDto(d.Id, d.PurchaseId, d.ProductId, d.Quantity, d.UnitCost)); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina detalle
    { var d = await db.PurchaseDetails.FindAsync(id); if (d is null) return NotFound(); db.PurchaseDetails.Remove(d); await db.SaveChangesAsync(); return NoContent(); }
}
