using Afisha.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Afisha.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        if (await db.Events.AnyAsync()) return;
        var venue = new Venue { Name = "Кинотеатр «Космос»", Address = "Центральная улица, 10" };
        var hall = new Hall { Name = "Зал 1", Venue = venue, Rows = 10, SeatsPerRow = 20 };
        db.Venues.Add(venue);
        db.Halls.Add(hall);
        for (int r = 1; r <= 10; r++)
            for (int n = 1; n <= 20; n++)
                db.Seats.Add(new Seat { Hall = hall, Row = r, Number = n });
        var film = new Event {
            Title = "Интерстеллар", Genre = "Фантастика", AgeRating = "12+",
            Description = "Команда исследователей отправляется за пределы нашей галактики, чтобы выяснить, есть ли у человечества будущее среди звёзд.",
            DurationMinutes = 169, PosterUrl = "https://images.unsplash.com/photo-1446776811953-b23d57bd21aa?w=900"
        };
        db.Events.Add(film);
        db.Sessions.Add(new Session { Event = film, Hall = hall, StartsAt = DateTime.UtcNow.AddDays(1).Date.AddHours(16), Price = 450 });
        await db.SaveChangesAsync();
    }
}
