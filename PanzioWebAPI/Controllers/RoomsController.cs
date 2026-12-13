using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Data;
using PanzioWebAPI.Dtos;
using PanzioWebAPI.DTOs;
using PanzioWebAPI.DTOs.Queries;
using PanzioWebAPI.Models;

namespace PanzioWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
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

    private static readonly string[] RoomSortFields = { "number", "pricepernight", "capacity", "floor" };

    [HttpGet("available")]
    public async Task<ActionResult<PagedResultDto<AvailableRoomDto>>> GetAvailable([FromQuery] AvailableRoomQueryDto filter)
    {
        var checkIn = filter.CheckIn!.Value;
        var checkOut = filter.CheckOut!.Value;

        if (checkOut <= checkIn)
        {
            ModelState.AddModelError(nameof(filter.CheckOut), "A távozás napjának az érkezés napjánál későbbinek kell lennie.");
            return ValidationProblem(ModelState);
        }

        var sortBy = filter.SortBy.ToLowerInvariant();
        if (!RoomSortFields.Contains(sortBy))
        {
            ModelState.AddModelError(nameof(filter.SortBy), "Érvénytelen rendezési mező. Lehetséges értékek: number, pricePerNight, capacity, floor.");
            return ValidationProblem(ModelState);
        }

        var direction = filter.SortDirection.ToLowerInvariant();
        if (direction != "asc" && direction != "desc")
        {
            ModelState.AddModelError(nameof(filter.SortDirection), "A rendezési irány asc vagy desc lehet.");
            return ValidationProblem(ModelState);
        }

        var guests = filter.Guests;
        var rooms = _db.Rooms.Where(x =>
            x.IsActive
            && x.RoomType.Capacity >= guests
            && !x.Bookings.Any(b =>
                b.Status != BookingStatuses.Cancelled
                && b.CheckIn < checkOut
                && b.CheckOut > checkIn));

        var totalCount = await rooms.CountAsync();

        var descending = direction == "desc";
        var ordered = sortBy switch
        {
            "pricepernight" => descending ? rooms.OrderByDescending(x => x.RoomType.PricePerNight) : rooms.OrderBy(x => x.RoomType.PricePerNight),
            "capacity" => descending ? rooms.OrderByDescending(x => x.RoomType.Capacity) : rooms.OrderBy(x => x.RoomType.Capacity),
            "floor" => descending ? rooms.OrderByDescending(x => x.Floor) : rooms.OrderBy(x => x.Floor),
            _ => descending ? rooms.OrderByDescending(x => x.Number) : rooms.OrderBy(x => x.Number)
        };

        var nights = checkOut.DayNumber - checkIn.DayNumber;

        var page = await ordered
            .ThenBy(x => x.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new AvailableRoomDto
            {
                Id = x.Id,
                Number = x.Number,
                Floor = x.Floor,
                RoomTypeId = x.RoomTypeId,
                RoomTypeName = x.RoomType.Name,
                Capacity = x.RoomType.Capacity,
                PricePerNight = x.RoomType.PricePerNight,
                Nights = nights
            })
            .ToListAsync();

        foreach (var item in page)
        {
            item.TotalPrice = Math.Round(item.Nights * item.PricePerNight, 2);
        }

        return Ok(new PagedResultDto<AvailableRoomDto>
        {
            Items = page,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        });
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