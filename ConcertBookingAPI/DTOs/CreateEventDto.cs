namespace ConcertBookingAPI.DTOs;
public record CreateEventDto(string Title, string Description, DateTime Date, string Venue, int Capacity, decimal Price, int CategoryId);