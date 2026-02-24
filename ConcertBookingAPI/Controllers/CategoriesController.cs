using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConcertBookingAPI.Data;
using ConcertBookingAPI.Models;

namespace ConcertBookingAPI.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    /// <summary>Visi koncerta zanri</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Categories.ToListAsync());

    /// <summary>Izveidot jaunu zanru (admin)</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] string name)
    {
        var category = new Category { Name = name };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return Ok(category);
    }
}