using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Data;
using PanzioWebAPI.DTOs;
using PanzioWebAPI.DTOs.Queries;
using PanzioWebAPI.Models;
using System.Linq.Expressions;

[Route("api/[controller]")]
[ApiController]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
public class BookingsController : ControllerBase
{
    private static readonly Expression<Func<Booking, BookingDto>> ToDto = x => new BookingDto
    {
        Id = x.Id,
        GuestId = x.GuestId,
        GuestName = x.Guest.Name,
        RoomId = x.RoomId,
        RoomNumber = x.Room.Number,
        CheckIn = x.CheckIn,
        CheckOut = x.CheckOut,
        NumberOfGuests = x.NumberOfGuests,
        Status = x.Status,
        TotalPrice = x.TotalPrice,
        CreatedAt = x.CreatedAt
    };
    private readonly PanzioDbContext _context;
    public BookingsController(PanzioDbContext context)
    {
        _context = context;
    }

    private static readonly string[] SortFields = { "checkin", "checkout", "totalprice", "createdat", "guestname", "roomnumber" };

    // GET: api/Booking
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<BookingDto>>> GetBookings([FromQuery] BookingQueryDto filter)
    {
        if (filter.From != null && filter.To != null && filter.To <= filter.From)
        {
            ModelState.AddModelError(nameof(filter.To), "A záró dátumnak a kezdő dátumnál későbbinek kell lennie.");
            return ValidationProblem(ModelState);
        }

        if (filter.Status != null && !BookingStatuses.All.Contains(filter.Status))
        {
            ModelState.AddModelError(nameof(filter.Status), $"Érvénytelen állapot. Lehetséges értékek: {string.Join(", ", BookingStatuses.All)}.");
            return ValidationProblem(ModelState);
        }

        var sortBy = filter.SortBy.ToLowerInvariant();
        if (!SortFields.Contains(sortBy))
        {
            ModelState.AddModelError(nameof(filter.SortBy), "Érvénytelen rendezési mező. Lehetséges értékek: checkIn, checkOut, totalPrice, createdAt, guestName, roomNumber.");
            return ValidationProblem(ModelState);
        }

        var direction = filter.SortDirection.ToLowerInvariant();
        if (direction != "asc" && direction != "desc")
        {
            ModelState.AddModelError(nameof(filter.SortDirection), "A rendezési irány asc vagy desc lehet.");
            return ValidationProblem(ModelState);
        }

        var bookings = _context.Bookings.AsQueryable();

        if (filter.From != null)
        {
            var from = filter.From.Value;
            bookings = bookings.Where(x => x.CheckOut > from);
        }

        if (filter.To != null)
        {
            var to = filter.To.Value;
            bookings = bookings.Where(x => x.CheckIn < to);
        }

        if (filter.Status != null)
        {
            bookings = bookings.Where(x => x.Status == filter.Status);
        }

        if (filter.GuestId != null)
        {
            bookings = bookings.Where(x => x.GuestId == filter.GuestId);
        }

        var totalCount = await bookings.CountAsync();

        var items = await ApplySort(bookings, sortBy, direction == "desc")
            .ThenBy(x => x.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(ToDto)
            .ToListAsync();

        return Ok(new PagedResultDto<BookingDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        });
    }

    // GET: api/Booking/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        var booking = await _context.Bookings.Where(x => x.Id == id).Select(ToDto).FirstOrDefaultAsync();
        if (booking == null)
        {
            return BookingNotFound(id);
        }

        return Ok(booking);
    }

    // PUT: api/Booking/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBooking(int id, SaveBookingDto dto)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return BookingNotFound(id);
        }

        if (booking.Status is not (BookingStatuses.Pending or BookingStatuses.Confirmed))
        {
            return RuleViolation($"Csak függő vagy megerősített foglalás módosítható. Jelenlegi állapot: {booking.Status}.");
        }

        var (room, error) = await ValidateAsync(dto, id);
        if (error != null)
        {
            return error;
        }

        booking.GuestId = dto.GuestId;
        booking.RoomId = dto.RoomId;
        booking.CheckIn = dto.CheckIn;
        booking.CheckOut = dto.CheckOut;
        booking.NumberOfGuests = dto.NumberOfGuests;
        booking.TotalPrice = CalculateTotalPrice(room!, dto.CheckIn, dto.CheckOut);

        await _context.SaveChangesAsync();
        return Ok(await GetDtoAsync(id));
    }

    // POST: api/Booking
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Booking>> PostBooking(SaveBookingDto dto)
    {
        var (room, error) = await ValidateAsync(dto, null);
        if (error != null)
        {
            return error;
        }

        var booking = new Booking
        {
            GuestId = dto.GuestId,
            RoomId = dto.RoomId,
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            NumberOfGuests = dto.NumberOfGuests,
            Status = BookingStatuses.Pending,
            TotalPrice = CalculateTotalPrice(room!, dto.CheckIn, dto.CheckOut),
            CreatedAt = DateTime.Now
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, await GetDtoAsync(booking.Id));
    }

    // DELETE: api/Booking/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return BookingNotFound(id);
        }

        if (booking.Status is not (BookingStatuses.Pending or BookingStatuses.Cancelled))
        {
            return RuleViolation($"Csak függő vagy lemondott foglalás törölhető. Jelenlegi állapot: {booking.Status}.");
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    [HttpPost("{id:int}/confirm")]
    public Task<ActionResult<BookingDto>> Confirm(int id)
    {
        return ChangeStatusAsync(id, BookingStatuses.Pending, BookingStatuses.Confirmed,
            "Csak függő foglalás erősíthető meg.");
    }

    [HttpPost("{id:int}/check-in")]
    public Task<ActionResult<BookingDto>> CheckIn(int id)
    {
        return ChangeStatusAsync(id, BookingStatuses.Confirmed, BookingStatuses.CheckedIn,
            "Bejelentkezni csak megerősített foglalással lehet.");
    }

    [HttpPost("{id:int}/check-out")]
    public Task<ActionResult<BookingDto>> CheckOut(int id)
    {
        return ChangeStatusAsync(id, BookingStatuses.CheckedIn, BookingStatuses.CheckedOut,
            "Kijelentkezni csak bejelentkezés után lehet.");
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<BookingDto>> Cancel(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return BookingNotFound(id);
        }

        if (booking.Status is not (BookingStatuses.Pending or BookingStatuses.Confirmed))
        {
            return RuleViolation($"Csak függő vagy megerősített foglalás mondható le. Jelenlegi állapot: {booking.Status}.");
        }

        if (DateOnly.FromDateTime(DateTime.Today) >= booking.CheckIn)
        {
            return RuleViolation("A foglalás csak az érkezés napja előtt mondható le.");
        }

        booking.Status = BookingStatuses.Cancelled;
        await _context.SaveChangesAsync();
        return Ok(await GetDtoAsync(id));
    }
    private async Task<ActionResult<BookingDto>> ChangeStatusAsync(int id, string requiredStatus, string newStatus, string errorMessage)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return BookingNotFound(id);
        }

        if (booking.Status != requiredStatus)
        {
            return RuleViolation($"{errorMessage} Jelenlegi állapot: {booking.Status}.");
        }

        booking.Status = newStatus;
        await _context.SaveChangesAsync();
        return Ok(await GetDtoAsync(id));
    }
    private async Task<(Room? Room, ActionResult? Error)> ValidateAsync(SaveBookingDto dto, int? currentBookingId)
    {
        if (dto.CheckOut <= dto.CheckIn)
        {
            ModelState.AddModelError(nameof(dto.CheckOut), "A távozás napjának az érkezés napjánál későbbinek kell lennie.");
            return (null, ValidationProblem(ModelState));
        }

        if (dto.CheckIn < DateOnly.FromDateTime(DateTime.Today))
        {
            return (null, RuleViolation("Az érkezés napja nem lehet a múltban."));
        }

        if (!await _context.Guests.AnyAsync(x => x.Id == dto.GuestId))
        {
            return (null, NotFoundProblem("vendég", dto.GuestId));
        }

        var room = await _context.Rooms.Include(x => x.RoomType).FirstOrDefaultAsync(x => x.Id == dto.RoomId);
        if (room == null)
        {
            return (null, NotFoundProblem("szoba", dto.RoomId));
        }

        if (!room.IsActive)
        {
            return (null, RuleViolation($"A(z) {room.Number} számú szoba nem aktív, nem foglalható."));
        }

        if (dto.NumberOfGuests > room.RoomType.Capacity)
        {
            return (null, RuleViolation($"A vendégek száma ({dto.NumberOfGuests}) meghaladja a szoba kapacitását ({room.RoomType.Capacity})."));
        }

        var hasOverlap = await _context.Bookings.AnyAsync(x =>
            x.RoomId == dto.RoomId
            && x.Id != currentBookingId
            && x.Status != BookingStatuses.Cancelled
            && x.CheckIn < dto.CheckOut
            && x.CheckOut > dto.CheckIn);

        if (hasOverlap)
        {
            return (null, Problem(detail: "A szoba a megadott időszakban már foglalt.", statusCode: StatusCodes.Status409Conflict));
        }

        return (room, null);
    }
    private static IOrderedQueryable<Booking> ApplySort(IQueryable<Booking> bookings, string sortBy, bool descending)
    {
        return sortBy switch
        {
            "checkout" => descending ? bookings.OrderByDescending(x => x.CheckOut) : bookings.OrderBy(x => x.CheckOut),
            "totalprice" => descending ? bookings.OrderByDescending(x => x.TotalPrice) : bookings.OrderBy(x => x.TotalPrice),
            "createdat" => descending ? bookings.OrderByDescending(x => x.CreatedAt) : bookings.OrderBy(x => x.CreatedAt),
            "guestname" => descending ? bookings.OrderByDescending(x => x.Guest.Name) : bookings.OrderBy(x => x.Guest.Name),
            "roomnumber" => descending ? bookings.OrderByDescending(x => x.Room.Number) : bookings.OrderBy(x => x.Room.Number),
            _ => descending ? bookings.OrderByDescending(x => x.CheckIn) : bookings.OrderBy(x => x.CheckIn)
        };
    }
    private static decimal CalculateTotalPrice(Room room, DateOnly checkIn, DateOnly checkOut)
    {
        var nights = checkOut.DayNumber - checkIn.DayNumber;
        return Math.Round(nights * room.RoomType.PricePerNight, 2);
    }

    private Task<BookingDto> GetDtoAsync(int id)
    {
        return _context.Bookings.Where(x => x.Id == id).Select(ToDto).FirstAsync();
    }

    private ObjectResult BookingNotFound(int id)
    {
        return NotFoundProblem("foglalás", id);
    }

    private ObjectResult NotFoundProblem(string entityName, int id)
    {
        return Problem(detail: $"Nem létezik {entityName} a(z) {id} azonosítóval.", statusCode: StatusCodes.Status404NotFound);
    }
    private ObjectResult RuleViolation(string detail)
    {
        return Problem(detail: detail, statusCode: StatusCodes.Status422UnprocessableEntity);
    }
}
