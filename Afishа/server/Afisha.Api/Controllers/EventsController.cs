using Afisha.Api.Data;
using Afisha.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Afisha.Api.Controllers;

[ApiController, Route("api/events")]
public class EventsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? genre, [FromQuery] string? age, [FromQuery] DateTime? date)
    {
        var q = db.Events.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(genre)) q = q.Where(x => x.Genre == genre);
        if (!string.IsNullOrWhiteSpace(age)) q = q.Where(x => x.AgeRating == age);
        var events = await q.OrderBy(x => x.Title).Select(x => new {
            x.Id, x.Title, x.Genre, x.AgeRating, x.Description, x.DurationMinutes, x.PosterUrl,
            Sessions = x.Sessions.Where(s => date == null || s.StartsAt.Date == date.Value.Date)
                .OrderBy(s => s.StartsAt).Select(s => new { s.Id, s.StartsAt, s.Price, Hall = s.Hall!.Name }).ToList()
        }).ToListAsync();
        return Ok(events);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await db.Events.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new { x.Id, x.Title, x.Genre, x.AgeRating, x.Description, x.DurationMinutes, x.PosterUrl,
                Sessions = x.Sessions.OrderBy(s => s.StartsAt).Select(s => new { s.Id, s.StartsAt, s.Price, Hall = s.Hall!.Name }).ToList() })
            .FirstOrDefaultAsync();
        return item is null ? NotFound() : Ok(item);
    }
}
