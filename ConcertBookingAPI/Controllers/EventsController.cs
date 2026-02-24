using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConcertBookingAPI.Data;
using ConcertBookingAPI.DTOs;
using ConcertBookingAPI.Models;

namespace ConcertBookingAPI.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _db;
    public EventsController(AppDbContext db) => _db = db;

    /// <summary>Dabut visus upcoming koncertus</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Events.Include(e => e.Category).ToListAsync());

    /// <summary>Dabut koncertu pec id</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ev = await _db.Events.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);
        return ev is null ? NotFound() : Ok(ev);
    }

    /// <summary>Izveidot jaunu koncertu</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateEventDto dto)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest("Category not found.");

        var ev = new Event
        {
            Title = dto.Title,
            Description = dto.Description,
            Date = dto.Date,
            Venue = dto.Venue,
            Capacity = dto.Capacity,
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };
        _db.Events.Add(ev);
        await _db.SaveChangesAsync();
        return Ok(ev);
    }
}