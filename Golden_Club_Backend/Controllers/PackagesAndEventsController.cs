using Golden_Club_Backend.Data;
using Golden_Club_Backend.DTOs;
using Golden_Club_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Controllers;

// CRUD de paquetes (combos/planes).
[ApiController]
[Route("api/[controller]")]
public class PackagesController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<PackageDto>>> GetAll() => // Lista paquetes
        Ok(await db.Packages.AsNoTracking().Select(p => new PackageDto(p.Id, p.Name, p.Description, p.DurationMinutes, p.Price, p.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<PackageDto>> GetById(int id) // Obtiene paquete
    { var p = await db.Packages.FindAsync(id); return p is null ? NotFound() : Ok(new PackageDto(p.Id, p.Name, p.Description, p.DurationMinutes, p.Price, p.State)); }
    [HttpPost] public async Task<ActionResult<PackageDto>> Create(PackageCreateDto dto) // Crea paquete
    { var p = new Package { Name = dto.Name, Description = dto.Description, DurationMinutes = dto.DurationMinutes, Price = dto.Price, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }; db.Packages.Add(p); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = p.Id }, new PackageDto(p.Id, p.Name, p.Description, p.DurationMinutes, p.Price, p.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, PackageUpdateDto dto) // Actualiza paquete
    { var p = await db.Packages.FindAsync(id); if (p is null) return NotFound(); p.Name = dto.Name; p.Description = dto.Description; p.DurationMinutes = dto.DurationMinutes; p.Price = dto.Price; p.State = dto.State; p.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina paquete
    { var p = await db.Packages.FindAsync(id); if (p is null) return NotFound(); db.Packages.Remove(p); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de items dentro de un paquete.
[ApiController]
[Route("api/[controller]")]
public class PackageItemsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<PackageItemDto>>> GetAll() => // Lista items
        Ok(await db.PackageItems.AsNoTracking().Select(i => new PackageItemDto(i.Id, i.PackageId, i.Name, i.Description, i.Quantity, i.Unit)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<PackageItemDto>> GetById(int id) // Obtiene item
    { var i = await db.PackageItems.FindAsync(id); return i is null ? NotFound() : Ok(new PackageItemDto(i.Id, i.PackageId, i.Name, i.Description, i.Quantity, i.Unit)); }
    [HttpPost] public async Task<ActionResult<PackageItemDto>> Create(PackageItemCreateDto dto) // Crea item
    { var i = new PackageItem { PackageId = dto.PackageId, Name = dto.Name, Description = dto.Description, Quantity = dto.Quantity, Unit = dto.Unit }; db.PackageItems.Add(i); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = i.Id }, new PackageItemDto(i.Id, i.PackageId, i.Name, i.Description, i.Quantity, i.Unit)); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina item
    { var i = await db.PackageItems.FindAsync(id); if (i is null) return NotFound(); db.PackageItems.Remove(i); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de reservas de eventos.
[ApiController]
[Route("api/[controller]")]
public class EventReservationsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<EventReservationDto>>> GetAll() => // Lista eventos
        Ok(await db.EventReservations.AsNoTracking().Select(e => new EventReservationDto(e.Id, e.ReservationId, e.PackageId, e.EventName, e.EventDate, e.ExpectedGuests, e.SpecialNotes, e.State)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<EventReservationDto>> GetById(int id) // Obtiene evento
    { var e = await db.EventReservations.FindAsync(id); return e is null ? NotFound() : Ok(new EventReservationDto(e.Id, e.ReservationId, e.PackageId, e.EventName, e.EventDate, e.ExpectedGuests, e.SpecialNotes, e.State)); }
    [HttpPost] public async Task<ActionResult<EventReservationDto>> Create(EventReservationCreateDto dto) // Crea evento
    { var e = new EventReservation { ReservationId = dto.ReservationId, PackageId = dto.PackageId, EventName = dto.EventName, EventDate = dto.EventDate, ExpectedGuests = dto.ExpectedGuests, SpecialNotes = dto.SpecialNotes, State = dto.State, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }; db.EventReservations.Add(e); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = e.Id }, new EventReservationDto(e.Id, e.ReservationId, e.PackageId, e.EventName, e.EventDate, e.ExpectedGuests, e.SpecialNotes, e.State)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, EventReservationUpdateDto dto) // Actualiza evento
    { var e = await db.EventReservations.FindAsync(id); if (e is null) return NotFound(); e.PackageId = dto.PackageId; e.EventName = dto.EventName; e.EventDate = dto.EventDate; e.ExpectedGuests = dto.ExpectedGuests; e.SpecialNotes = dto.SpecialNotes; e.State = dto.State; e.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina evento
    { var e = await db.EventReservations.FindAsync(id); if (e is null) return NotFound(); db.EventReservations.Remove(e); await db.SaveChangesAsync(); return NoContent(); }
}

// CRUD de invitados de un evento.
[ApiController]
[Route("api/[controller]")]
public class EventGuestsController(GoldenClubDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<EventGuestDto>>> GetAll() => // Lista invitados
        Ok(await db.EventGuests.AsNoTracking().Select(g => new EventGuestDto(g.Id, g.EventBookingId, g.FirstName, g.LastName, g.Phone, g.Attended)).ToListAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<EventGuestDto>> GetById(int id) // Obtiene invitado
    { var g = await db.EventGuests.FindAsync(id); return g is null ? NotFound() : Ok(new EventGuestDto(g.Id, g.EventBookingId, g.FirstName, g.LastName, g.Phone, g.Attended)); }
    [HttpPost] public async Task<ActionResult<EventGuestDto>> Create(EventGuestCreateDto dto) // Crea invitado
    { var g = new EventGuest { EventBookingId = dto.EventBookingId, FirstName = dto.FirstName, LastName = dto.LastName, Phone = dto.Phone, Attended = dto.Attended }; db.EventGuests.Add(g); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById), new { id = g.Id }, new EventGuestDto(g.Id, g.EventBookingId, g.FirstName, g.LastName, g.Phone, g.Attended)); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, EventGuestUpdateDto dto) // Actualiza invitado
    { var g = await db.EventGuests.FindAsync(id); if (g is null) return NotFound(); g.FirstName = dto.FirstName; g.LastName = dto.LastName; g.Phone = dto.Phone; g.Attended = dto.Attended; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) // Elimina invitado
    { var g = await db.EventGuests.FindAsync(id); if (g is null) return NotFound(); db.EventGuests.Remove(g); await db.SaveChangesAsync(); return NoContent(); }
}
