using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagement.API.Data;

namespace ProductManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatabaseController : ControllerBase
{
    private readonly AppDbContext _db;

    public DatabaseController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Check()
    {
        if (!await _db.Database.CanConnectAsync())
            return StatusCode(503, "Database unavailable");

        var migrations = await _db.Database.GetAppliedMigrationsAsync();
        return Ok(new { status = "Connected", migrations });
    }
}