using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstatePlatform.Domain.Entities;
using RealEstatePlatform.Domain.Enums;
using RealEstatePlatform.Infrastructure.Data;

namespace RealEstatePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
    {
        return await context.Bookings.Include(b => b.Property).ToListAsync();
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] BookingStatus status)
    {
        var booking = await context.Bookings.Include(b => b.Property).FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null) return NotFound();

        booking.Status = status;

        if (status == BookingStatus.Confirmed && booking.Property != null)
        {
            booking.Property.Status = PropertyStatus.Booked;
        }

        await context.SaveChangesAsync();
        return NoContent();
    }
}
