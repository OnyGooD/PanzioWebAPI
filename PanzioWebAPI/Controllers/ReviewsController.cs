using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Data;
using PanzioWebAPI.DTOs;
using PanzioWebAPI.Models;

namespace PanzioWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
public class ReviewsController : ControllerBase
{
    private static readonly Expression<Func<Review, ReviewDto>> ToDto = x => new ReviewDto
    {
        Id = x.Id,
        BookingId = x.BookingId,
        GuestName = x.Booking.Guest.Name,
        RoomNumber = x.Booking.Room.Number,
        Rating = x.Rating,
        Comment = x.Comment,
        CreatedAt = x.CreatedAt
    };

    private readonly PanzioDbContext _db;

    public ReviewsController(PanzioDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReviewDto>>> GetAll()
    {
        var reviews = await _db.Reviews
            .OrderByDescending(x => x.CreatedAt)
            .Select(ToDto)
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReviewDto>> GetById(int id)
    {
        var review = await _db.Reviews.Where(x => x.Id == id).Select(ToDto).FirstOrDefaultAsync();
        if (review == null)
        {
            return Problem(detail: $"Nem létezik értékelés a(z) {id} azonosítóval.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(review);
    }

    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(SaveReviewDto dto)
    {
        var booking = await _db.Bookings.FindAsync(dto.BookingId);
        if (booking == null)
        {
            return Problem(detail: $"Nem létezik foglalás a(z) {dto.BookingId} azonosítóval.", statusCode: StatusCodes.Status404NotFound);
        }

        if (booking.Status != BookingStatuses.CheckedOut)
        {
            return Problem(
                detail: $"Értékelést csak lezárult (kijelentkezett) foglalásra lehet adni. Jelenlegi állapot: {booking.Status}.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        if (await _db.Reviews.AnyAsync(x => x.BookingId == dto.BookingId))
        {
            return Problem(detail: "Ehhez a foglaláshoz már tartozik értékelés.", statusCode: StatusCodes.Status409Conflict);
        }

        var review = new Review
        {
            BookingId = dto.BookingId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.Now
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        var created = await _db.Reviews.Where(x => x.Id == review.Id).Select(ToDto).FirstAsync();
        return CreatedAtAction(nameof(GetById), new { id = review.Id }, created);
    }
}