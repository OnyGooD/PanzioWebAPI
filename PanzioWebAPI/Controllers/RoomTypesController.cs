using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Data;
using PanzioWebAPI.Dtos;
using PanzioWebAPI.Models;

namespace PanzioWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public class RoomTypesController : ControllerBase
{
    private readonly PanzioDbContext _db;

    public RoomTypesController(PanzioDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoomTypeDto>>> GetAll()
    {
        var roomTypes = await _db.RoomTypes.OrderBy(x => x.Name).ToListAsync();
        return Ok(roomTypes.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomTypeDto>> GetById(int id)
    {
        var roomType = await _db.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return NotFoundProblem(id);
        }

        return Ok(ToDto(roomType));
    }

    [HttpPost]
    public async Task<ActionResult<RoomTypeDto>> Create(SaveRoomTypeDto dto)
    {
        var name = dto.Name.Trim();
        if (await _db.RoomTypes.AnyAsync(x => x.Name == name))
        {
            return Problem(detail: $"Már létezik '{name}' nevű szobatípus.", statusCode: StatusCodes.Status409Conflict);
        }

        var roomType = new RoomType
        {
            Name = name,
            Capacity = dto.Capacity,
            PricePerNight = dto.PricePerNight,
            Description = dto.Description
        };

        _db.RoomTypes.Add(roomType);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = roomType.Id }, ToDto(roomType));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RoomTypeDto>> Update(int id, SaveRoomTypeDto dto)
    {
        var roomType = await _db.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return NotFoundProblem(id);
        }

        var name = dto.Name.Trim();
        if (await _db.RoomTypes.AnyAsync(x => x.Name == name && x.Id != id))
        {
            return Problem(detail: $"Már létezik '{name}' nevű szobatípus.", statusCode: StatusCodes.Status409Conflict);
        }

        roomType.Name = name;
        roomType.Capacity = dto.Capacity;
        roomType.PricePerNight = dto.PricePerNight;
        roomType.Description = dto.Description;

        await _db.SaveChangesAsync();
        return Ok(ToDto(roomType));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var roomType = await _db.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return NotFoundProblem(id);
        }

        if (await _db.Rooms.AnyAsync(x => x.RoomTypeId == id))
        {
            return Problem(detail: "A szobatípus nem törölhető, mert tartozik hozzá szoba.", statusCode: StatusCodes.Status409Conflict);
        }

        _db.RoomTypes.Remove(roomType);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private ObjectResult NotFoundProblem(int id)
    {
        return Problem(detail: $"Nem létezik szobatípus a(z) {id} azonosítóval.", statusCode: StatusCodes.Status404NotFound);
    }

    private static RoomTypeDto ToDto(RoomType roomType)
    {
        return new RoomTypeDto
        {
            Id = roomType.Id,
            Name = roomType.Name,
            Capacity = roomType.Capacity,
            PricePerNight = roomType.PricePerNight,
            Description = roomType.Description
        };
    }
}