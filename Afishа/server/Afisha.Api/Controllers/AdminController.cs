using Afisha.Api.Contracts;
using Afisha.Api.Data;
using Afisha.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Afisha.Api.Controllers;
[ApiController, Route("api/admin")]
public class AdminController(AppDbContext db, IConfiguration config) : ControllerBase
{
    private bool Authorized() => Request.Headers["X-Admin-Token"] == (config["Admin:Token"] ?? "admin-secret");
    [HttpGet("bookings")]
    public async Task<IActionResult> Bookings([FromQuery] string? search)
    {
        if (!Authorized()) return Unauthorized();
        var q = db.Bookings.AsNoTracking().Include(x => x.BookingSeats).Where(x => !x.IsCancelled);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Code.Contains(search) || x.CustomerName.Contains(search) || x.Email.Contains(search));
        return Ok(await q.OrderByDescending(x => x.CreatedAt).Select(x => new { x.Id, x.Code, x.CustomerName, x.Email, x.Phone, x.CreatedAt, SeatsCount = x.BookingSeats.Count }).ToListAsync());
    }
    [HttpPost("events")]
    public async Task<IActionResult> AddEvent(CreateEventRequest r)
    {
        if (!Authorized()) return Unauthorized();
        var e = new Event { Title = r.Title, Genre = r.Genre, AgeRating = r.AgeRating, Description = r.Description, DurationMinutes = r.DurationMinutes, PosterUrl = r.PosterUrl };
        db.Events.Add(e); await db.SaveChangesAsync(); return Ok(e);
    }
    [HttpDelete("events/{id:int}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        if (!Authorized()) return Unauthorized();
        var e = await db.Events.FindAsync(id); if (e is null) return NotFound();
        db.Events.Remove(e); await db.SaveChangesAsync(); return NoContent();
    }
    [HttpPost("sessions")]
    public async Task<IActionResult> AddSession(CreateSessionRequest r)
    {
        if (!Authorized()) return Unauthorized();
        if (!await db.Events.AnyAsync(x => x.Id == r.EventId) || !await db.Halls.AnyAsync(x => x.Id == r.HallId)) return BadRequest();
        var s = new Session { EventId = r.EventId, HallId = r.HallId, StartsAt = r.StartsAt, Price = r.Price };
        db.Sessions.Add(s); await db.SaveChangesAsync(); return Ok(s);
    }
    [HttpDelete("sessions/{id:int}")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        if (!Authorized()) return Unauthorized();
        var s = await db.Sessions.FindAsync(id); if (s is null) return NotFound();
        db.Sessions.Remove(s); await db.SaveChangesAsync(); return NoContent();
    }
    [HttpDelete("bookings/{id:int}")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        if (!Authorized()) return Unauthorized();
        var b = await db.Bookings.Include(x => x.BookingSeats).FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();
        b.IsCancelled = true; db.BookingSeats.RemoveRange(b.BookingSeats); await db.SaveChangesAsync(); return NoContent();
    }
}
