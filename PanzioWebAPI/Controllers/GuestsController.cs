using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Models;
using PanzioWebAPI.Data;
using PanzioWebAPI.DTOs;

[Route("api/[controller]")]
[ApiController]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public class GuestsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    public GuestsController(PanzioDbContext context)
    {
        _context = context;
    }

    // GET: api/Guest
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestDto>>> GetGuests()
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
            return NotFoundProblem(id);
        }

        return Ok(ToDto(guest));
    }

    // PUT: api/Guest/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGuest(int id, SaveGuestDto dto)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFoundProblem(id);
        }

        var email = dto.Email.Trim();
        if (await _context.Guests.AnyAsync(x => x.Email == email && x.Id != id))
        {
            return Problem(detail: $"Már létezik vendég a(z) '{email}' e-mail címmel.", statusCode: StatusCodes.Status409Conflict);
        }

        guest.Name = dto.Name.Trim();
        guest.Email = email;
        guest.Phone = dto.Phone;

        await _context.SaveChangesAsync();
        return Ok(ToDto(guest));
    }

    // POST: api/Guest
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GuestDto>> PostGuest(SaveGuestDto dto)
    {
        var email = dto.Email.Trim();
        if (await _context.Guests.AnyAsync(x => x.Email == email))
        {
            return Problem(detail: $"Már létezik vendég a(z) '{email}' e-mail címmel.", statusCode: StatusCodes.Status409Conflict);
        }

        var guest = new Guest
        {
            Name = dto.Name.Trim(),
            Email = email,
            Phone = dto.Phone,
            RegisteredAt = DateTime.Now
        };

        _context.Guests.Add(guest);
        await _context  .SaveChangesAsync();

        return CreatedAtAction(nameof(GetGuest), new { id = guest.Id }, ToDto(guest));
    }

    // DELETE: api/Guest/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGuest(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFoundProblem(id);
        }
        if (await _context.Bookings.AnyAsync(x => x.GuestId == id))
        {
            return Problem(detail: "A vendég nem törölhető, mert tartoznak hozzá foglalások.", statusCode: StatusCodes.Status409Conflict);
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return NoContent();
    }
    private ObjectResult NotFoundProblem(int id)
    {
        return Problem(detail: $"Nem létezik vendég a(z) {id} azonosítóval.", statusCode: StatusCodes.Status404NotFound);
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
