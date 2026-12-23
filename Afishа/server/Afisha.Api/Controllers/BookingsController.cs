using Afisha.Api.Contracts;
using Afisha.Api.Data;
using Afisha.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Afisha.Api.Controllers;
[ApiController, Route("api/bookings")]
public class BookingsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest req)
    {
        if (req.SeatIds is null || req.SeatIds.Count is < 1 or > 5 || req.SeatIds.Distinct().Count() != req.SeatIds.Count)
            return BadRequest(new { message = "Выберите от 1 до 5 разных мест." });
        if (string.IsNullOrWhiteSpace(req.CustomerName) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Phone))
            return BadRequest(new { message = "Заполните контактные данные." });
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        try
        {
            var session = await db.Sessions.FindAsync(req.SessionId);
            if (session is null) return NotFound();
            var validSeats = await db.Seats.CountAsync(s => req.SeatIds.Contains(s.Id) && s.HallId == session.HallId);
            if (validSeats != req.SeatIds.Count) return BadRequest(new { message = "Некорректный выбор мест." });
            var booking = new Booking {
                Code = Convert.ToHexString(Guid.NewGuid().ToByteArray())[..8],
                CustomerName = req.CustomerName.Trim(), Email = req.Email.Trim(), Phone = req.Phone.Trim()
            };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();
            foreach (var seatId in req.SeatIds)
                db.BookingSeats.Add(new BookingSeat { BookingId = booking.Id, SessionId = req.SessionId, SeatId = seatId });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return Ok(new { booking.Code, booking.CustomerName, booking.Email, booking.Phone, Seats = req.SeatIds });
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync();
            return Conflict(new { message = "Одно или несколько мест уже забронированы. Обновите схему зала." });
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            return Conflict(new { message = "Не удалось выполнить бронирование. Попробуйте ещё раз." });
        }
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> Get(string code)
    {
        var b = await db.Bookings.AsNoTracking().Include(x => x.BookingSeats)
            .FirstOrDefaultAsync(x => x.Code == code && !x.IsCancelled);
        return b is null ? NotFound() : Ok(new { b.Code, b.CustomerName, b.Email, b.Phone, b.CreatedAt, Seats = b.BookingSeats.Select(x => x.SeatId) });
    }
}
