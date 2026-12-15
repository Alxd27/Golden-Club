using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de categorías de producto.
[ApiController]
[Route("api/[controller]")]
public class ProductCategoriesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<ProductCategoryDto>>> GetAll() => // Lista categorías
        Ok(await db.ProductCategories.AsNoTracking().Select(x => new ProductCategoryDto(x.Id, x.Name, x.Description, x.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ProductCategoryDto>> GetById(int id) // Obtiene categoría
    { var x = await db.ProductCategories.FindAsync(id); return x is null ? NotFound() : Ok(new ProductCategoryDto(x.Id, x.Name, x.Description, x.State)); }
    [HttpPost] public async Task<ActionResult<ProductCategoryDto>> Create(ProductCategoryCreateDto dto) // Crea categoría
    { var x = new ProductCategory { Name = dto.Name, Description = dto.Description, State = dto.State }; db.ProductCategories.Add(x); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = x.Id }, new ProductCategoryDto(x.Id, x.Name, x.Description, x.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, ProductCategoryUpdateDto dto) // Actualiza categoría
    { var x = await db.ProductCategories.FindAsync(id); if (x is null) return NotFound(); x.Name = dto.Name; x.Description = dto.Description; x.State = dto.State; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina categoría
    { var x = await db.ProductCategories.FindAsync(id); if (x is null) return NotFound(); db.ProductCategories.Remove(x); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de productos (inventario/bar).
[ApiController]
[Route("api/[controller]")]
public class ProductsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll() => // Lista productos
        Ok(await db.Products.AsNoTracking().Select(p => new ProductDto(p.Id, p.ProductCategoryId, p.Code, p.Name, p.Description, p.Unit, p.Stock, p.SalePrice, p.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ProductDto>> GetById(int id) // Obtiene producto
    { var p = await db.Products.FindAsync(id); return p is null ? NotFound() : Ok(new ProductDto(p.Id, p.ProductCategoryId, p.Code, p.Name, p.Description, p.Unit, p.Stock, p.SalePrice, p.State)); }
    [HttpPost] public async Task<ActionResult<ProductDto>> Create(ProductCreateDto dto) // Crea producto
    { var p = new Product { ProductCategoryId = dto.ProductCategoryId, Code = dto.Code, Name = dto.Name, Description = dto.Description, Unit = dto.Unit, Stock = dto.Stock, SalePrice = dto.SalePrice, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }; db.Products.Add(p); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = p.Id }, new ProductDto(p.Id, p.ProductCategoryId, p.Code, p.Name, p.Description, p.Unit, p.Stock, p.SalePrice, p.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, ProductUpdateDto dto) // Actualiza producto
    { var p = await db.Products.FindAsync(id); if (p is null) return NotFound(); p.ProductCategoryId = dto.ProductCategoryId; p.Code = dto.Code; p.Name = dto.Name; p.Description = dto.Description; p.Unit = dto.Unit; p.Stock = dto.Stock; p.SalePrice = dto.SalePrice; p.State = dto.State; p.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Borrado lógico
    { var p = await db.Products.FindAsync(id); if (p is null) return NotFound(); p.DeletedAt = DateTime.UtcNow; p.State = "inactive"; await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de proveedores.
[ApiController]
[Route("api/[controller]")]
public class SuppliersController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<SupplierDto>>> GetAll() => // Lista proveedores
        Ok(await db.Suppliers.AsNoTracking().Select(s => new SupplierDto(s.Id, s.TaxId, s.CompanyName, s.Phone, s.Email, s.Address, s.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<SupplierDto>> GetById(int id) // Obtiene proveedor
    { var s = await db.Suppliers.FindAsync(id); return s is null ? NotFound() : Ok(new SupplierDto(s.Id, s.TaxId, s.CompanyName, s.Phone, s.Email, s.Address, s.State)); }
    [HttpPost] public async Task<ActionResult<SupplierDto>> Create(SupplierCreateDto dto) // Crea proveedor
    { var s = new Supplier { TaxId = dto.TaxId, CompanyName = dto.CompanyName, Phone = dto.Phone, Email = dto.Email, Address = dto.Address, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }; db.Suppliers.Add(s); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = s.Id }, new SupplierDto(s.Id, s.TaxId, s.CompanyName, s.Phone, s.Email, s.Address, s.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, SupplierUpdateDto dto) // Actualiza proveedor
    { var s = await db.Suppliers.FindAsync(id); if (s is null) return NotFound(); s.TaxId = dto.TaxId; s.CompanyName = dto.CompanyName; s.Phone = dto.Phone; s.Email = dto.Email; s.Address = dto.Address; s.State = dto.State; s.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Borrado lógico
    { var s = await db.Suppliers.FindAsync(id); if (s is null) return NotFound(); s.DeletedAt = DateTime.UtcNow; s.State = "inactive"; await db.SaveChangesAsync(); return NoContent(); }
}
