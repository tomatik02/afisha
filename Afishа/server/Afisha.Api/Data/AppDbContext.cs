using Afisha.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Afisha.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingSeat> BookingSeats => Set<BookingSeat>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Booking>().HasIndex(x => x.Code).IsUnique();
        b.Entity<BookingSeat>().HasIndex(x => new { x.SessionId, x.SeatId }).IsUnique();
        b.Entity<BookingSeat>().HasOne(x => x.Booking).WithMany(x => x.BookingSeats).HasForeignKey(x => x.BookingId);
        b.Entity<BookingSeat>().HasOne(x => x.Seat).WithMany().HasForeignKey(x => x.SeatId);
        b.Entity<Session>().HasOne(x => x.Event).WithMany(x => x.Sessions).HasForeignKey(x => x.EventId);
        b.Entity<Session>().HasOne(x => x.Hall).WithMany(x => x.Sessions).HasForeignKey(x => x.HallId);
        b.Entity<Hall>().HasOne(x => x.Venue).WithMany(x => x.Halls).HasForeignKey(x => x.VenueId);
    }
}
