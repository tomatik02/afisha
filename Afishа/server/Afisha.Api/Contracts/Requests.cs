namespace Afisha.Api.Contracts;
public record CreateBookingRequest(int SessionId, List<int> SeatIds, string CustomerName, string Email, string Phone);
public record CreateEventRequest(string Title, string Genre, string AgeRating, string Description, int DurationMinutes, string PosterUrl);
public record CreateSessionRequest(int EventId, int HallId, DateTime StartsAt, decimal Price);
