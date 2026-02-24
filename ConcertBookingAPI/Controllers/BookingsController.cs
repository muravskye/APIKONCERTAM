using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ConcertBookingAPI.Data;
using ConcertBookingAPI.DTOs;
using ConcertBookingAPI.Models;

namespace ConcertBookingAPI.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;
    public BookingsController(AppDbContext db) => _db = db;

    /// <summary>Dabut visus bookingus registretajam lietotajam</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var bookings = await _db.Bookings
            .Include(b => b.Event)
            .Where(b => b.UserId == userId)
            .ToListAsync();
        return Ok(bookings);
    }

    /// <summary>rezervet biletes koncertam</summary>
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var ev = await _db.Events.FindAsync(dto.EventId);

        if (ev is null) return NotFound("Event not found.");
        if (dto.Seats <= 0) return BadRequest("Must book at least 1 seat.");

        var bookedSeats = await _db.Bookings
            .Where(b => b.EventId == dto.EventId)
            .SumAsync(b => b.Seats);

        if (bookedSeats + dto.Seats > ev.Capacity)
            return BadRequest($"Not enough seats. Only {ev.Capacity - bookedSeats} remaining.");

        var booking = new Booking
        {
            UserId = userId,
            EventId = dto.EventId,
            Seats = dto.Seats
        };
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        return Ok(booking);
    }
}