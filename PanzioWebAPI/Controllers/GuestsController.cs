using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Models;
using PanzioWebAPI.Data;
using PanzioWebAPI.DTOs;

[Route("api/[controller]")]
[ApiController]
public class GuestsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    public GuestsController(PanzioDbContext context)
    {
        _context = context;
    }

    // GET: api/Guest
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestDto>>> GetGuest()
    {
        var guests = await _context.Guests.OrderBy(x => x.Name).ToListAsync();
        return Ok(guests.Select(ToDto).ToList());
    }

    // GET: api/Guest/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GuestDto>> GetGuest(int id)
    {
        var guest = await _context.Guests.FindAsync(id);

        if (guest == null)
        {
            return NotFound();
        }

        return Ok(ToDto(guest));
    }

    // PUT: api/Guest/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGuest(int? id, Guest guest)
    {
        if (id != guest.Id)
        {
            return BadRequest();
        }

        _context.Entry(guest).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GuestExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Guest
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Guest>> PostGuest(Guest guest)
    {
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetGuest", new { id = guest.Id }, guest);
    }

    // DELETE: api/Guest/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGuest(int? id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GuestExists(int? id)
    {
        return _context.Guests.Any(e => e.Id == id);
    }
    private static GuestDto ToDto(Guest guest)
    {
        return new GuestDto
        {
            Id = guest.Id,
            Name = guest.Name,
            Email = guest.Email,
            Phone = guest.Phone,
            RegisteredAt = guest.RegisteredAt
        };
    }
}
