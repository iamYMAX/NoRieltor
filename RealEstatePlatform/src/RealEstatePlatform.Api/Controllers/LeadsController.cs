using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstatePlatform.Domain.Entities;
using RealEstatePlatform.Domain.Enums;
using RealEstatePlatform.Infrastructure.Data;

namespace RealEstatePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeadsController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Lead>>> GetLeads()
    {
        return await context.Leads.Include(l => l.Property).ToListAsync();
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] LeadStatus status)
    {
        var lead = await context.Leads.FindAsync(id);
        if (lead == null) return NotFound();

        lead.Status = status;
        await context.SaveChangesAsync();
        return NoContent();
    }
}
