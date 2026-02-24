namespace ConcertBookingAPI.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g. Rock, Pop, Jazz
    public ICollection<Event> Events { get; set; } = new List<Event>();
}