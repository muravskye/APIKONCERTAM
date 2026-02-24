namespace ConcertBookingAPI.Models;

public class Booking
{
    public int Id { get; set; }
    public int Seats { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int EventId { get; set; }
    public Event Event { get; set; } = null!;
}