using Afisha.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Afisha.Api.Controllers;
[ApiController, Route("api/sessions")]
public class SessionsController(AppDbContext db) : ControllerBase
{
    [HttpGet("{id:int}/seats")]
    public async Task<IActionResult> Seats(int id)
    {
        var session = await db.Sessions.AsNoTracking().Include(x => x.Hall).FirstOrDefaultAsync(x => x.Id == id);
        if (session is null) return NotFound();
        var taken = await db.BookingSeats.Where(x => x.SessionId == id && !x.Booking!.IsCancelled).Select(x => x.SeatId).ToListAsync();
        var seats = await db.Seats.Where(x => x.HallId == session.HallId).OrderBy(x => x.Row).ThenBy(x => x.Number)
            .Select(x => new { x.Id, x.Row, x.Number, IsTaken = taken.Contains(x.Id) }).ToListAsync();
        return Ok(new { session.Id, session.Price, Hall = session.Hall!.Name, Seats = seats });
    }
}
