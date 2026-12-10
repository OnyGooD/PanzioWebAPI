using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Data;
using PanzioWebAPI.Dtos;
using PanzioWebAPI.Models;

namespace PanzioWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly PanzioDbContext _db;

    public RoomsController(PanzioDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetAll()
    {
        var rooms = await _db.Rooms
            .Include(x => x.RoomType)
            .OrderBy(x => x.Number)
            .ToListAsync();

        return Ok(rooms.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> GetById(int id)
    {
        var room = await _db.Rooms.Include(x => x.RoomType).FirstOrDefaultAsync(x => x.Id == id);
        if (room == null)
        {
            return RoomNotFound(id);
        }

        return Ok(ToDto(room));
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(SaveRoomDto dto)
    {
        var number = dto.Number.Trim();
        if (await _db.Rooms.AnyAsync(x => x.Number == number))
        {
            return Problem(detail: $"Már létezik '{number}' számú szoba.", statusCode: StatusCodes.Status409Conflict);
        }

        var roomType = await _db.RoomTypes.FindAsync(dto.RoomTypeId);
        if (roomType == null)
        {
            return RoomTypeNotFound(dto.RoomTypeId);
        }

        var room = new Room
        {
            Number = number,
            Floor = dto.Floor,
            IsActive = dto.IsActive,
            RoomTypeId = roomType.Id,
            RoomType = roomType
        };

        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, ToDto(room));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RoomDto>> Update(int id, SaveRoomDto dto)
    {
        var room = await _db.Rooms.Include(x => x.RoomType).FirstOrDefaultAsync(x => x.Id == id);
        if (room == null)
        {
            return RoomNotFound(id);
        }

        var number = dto.Number.Trim();
        if (await _db.Rooms.AnyAsync(x => x.Number == number && x.Id != id))
        {
            return Problem(detail: $"Már létezik '{number}' számú szoba.", statusCode: StatusCodes.Status409Conflict);
        }

        var roomType = await _db.RoomTypes.FindAsync(dto.RoomTypeId);
        if (roomType == null)
        {
            return RoomTypeNotFound(dto.RoomTypeId);
        }

        room.Number = number;
        room.Floor = dto.Floor;
        room.IsActive = dto.IsActive;
        room.RoomTypeId = roomType.Id;
        room.RoomType = roomType;

        await _db.SaveChangesAsync();
        return Ok(ToDto(room));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null)
        {
            return RoomNotFound(id);
        }

        if (await _db.Bookings.AnyAsync(x => x.RoomId == id))
        {
            return Problem(detail: "A szoba nem törölhető, mert tartoznak hozzá foglalások. Inaktiválja inkább a szobát.", statusCode: StatusCodes.Status409Conflict);
        }

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private ObjectResult RoomNotFound(int id)
    {
        return Problem(detail: $"Nem létezik szoba a(z) {id} azonosítóval.", statusCode: StatusCodes.Status404NotFound);
    }

    private ObjectResult RoomTypeNotFound(int id)
    {
        return Problem(detail: $"Nem létezik szobatípus a(z) {id} azonosítóval.", statusCode: StatusCodes.Status404NotFound);
    }

    private static RoomDto ToDto(Room room)
    {
        return new RoomDto
        {
            Id = room.Id,
            Number = room.Number,
            Floor = room.Floor,
            IsActive = room.IsActive,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = room.RoomType.Name,
            Capacity = room.RoomType.Capacity,
            PricePerNight = room.RoomType.PricePerNight
        };
    }
}