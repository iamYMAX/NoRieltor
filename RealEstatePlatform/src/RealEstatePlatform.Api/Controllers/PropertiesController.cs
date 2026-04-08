using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstatePlatform.Domain.Entities;
using RealEstatePlatform.Domain.Enums;
using RealEstatePlatform.Infrastructure.Data;

namespace RealEstatePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Property>>> GetProperties([FromQuery] PropertyStatus? status)
    {
        var query = context.Properties.Include(p => p.Photos).AsQueryable();
        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }
        return await query.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Property>> GetProperty(int id)
    {
        var property = await context.Properties.Include(p => p.Photos).FirstOrDefaultAsync(p => p.Id == id);
        if (property == null) return NotFound();
        return property;
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] PropertyStatus status)
    {
        var property = await context.Properties.FindAsync(id);
        if (property == null) return NotFound();

        property.Status = status;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProperty(int id)
    {
        var property = await context.Properties.FindAsync(id);
        if (property == null) return NotFound();

        context.Properties.Remove(property);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
