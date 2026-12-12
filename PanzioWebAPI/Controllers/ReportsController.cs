using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Data;
using PanzioWebAPI.DTOs.Reports;
using PanzioWebAPI.Models;

namespace PanzioWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private static readonly string[] RevenueStatuses =
    {
        BookingStatuses.Confirmed,
        BookingStatuses.CheckedIn,
        BookingStatuses.CheckedOut
    };

    private readonly PanzioDbContext _db;

    public ReportsController(PanzioDbContext db)
    {
        _db = db;
    }

    [HttpGet("occupancy")]
    public async Task<ActionResult<List<RoomTypeOccupancyDto>>> GetOccupancy([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        if (to <= from)
        {
            ModelState.AddModelError(nameof(to), "A záró dátumnak a kezdő dátumnál későbbinek kell lennie.");
            return ValidationProblem(ModelState);
        }

        var result = await _db.RoomTypes
            .OrderBy(x => x.Name)
            .Select(x => new RoomTypeOccupancyDto
            {
                RoomTypeId = x.Id,
                RoomTypeName = x.Name,
                ActiveRooms = x.Rooms.Count(r => r.IsActive),
                BookedRooms = x.Rooms.Count(r => r.Bookings.Any(b =>
                    b.Status != BookingStatuses.Cancelled && b.CheckIn < to && b.CheckOut > from)),
                BookingCount = x.Rooms.SelectMany(r => r.Bookings).Count(b =>
                    b.Status != BookingStatuses.Cancelled && b.CheckIn < to && b.CheckOut > from)
            })
            .ToListAsync();

        foreach (var item in result)
        {
            item.OccupancyPercent = item.ActiveRooms == 0
                ? 0
                : Math.Round(Math.Min(item.BookedRooms, item.ActiveRooms) * 100.0 / item.ActiveRooms, 1);
        }

        return Ok(result);
    }

    [HttpGet("revenue")]
    public async Task<ActionResult<List<RevenueDto>>> GetRevenue([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        if (to <= from)
        {
            ModelState.AddModelError(nameof(to), "A záró dátumnak a kezdő dátumnál későbbinek kell lennie.");
            return ValidationProblem(ModelState);
        }

        var result = await _db.Bookings
            .Where(x => RevenueStatuses.Contains(x.Status) && x.CheckIn >= from && x.CheckIn < to)
            .GroupBy(x => new { x.CheckIn.Year, x.CheckIn.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new RevenueDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                BookingCount = g.Count(),
                Revenue = g.Sum(x => x.TotalPrice)
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("room-ratings")]
    public async Task<ActionResult<List<RoomRatingDto>>> GetRoomRatings()
    {
        var result = await _db.Reviews
            .GroupBy(x => new { x.Booking.RoomId, x.Booking.Room.Number })
            .Select(g => new RoomRatingDto
            {
                RoomId = g.Key.RoomId,
                RoomNumber = g.Key.Number,
                ReviewCount = g.Count(),
                AverageRating = g.Average(x => x.Rating)
            })
            .OrderByDescending(x => x.AverageRating)
            .ThenBy(x => x.RoomNumber)
            .ToListAsync();

        foreach (var item in result)
        {
            item.AverageRating = Math.Round(item.AverageRating, 2);
        }

        return Ok(result);
    }

    [HttpGet("top-guests")]
    public async Task<ActionResult<List<TopGuestDto>>> GetTopGuests([FromQuery] int count = 5)
    {
        if (count < 1 || count > 50)
        {
            ModelState.AddModelError(nameof(count), "A darabszám 1 és 50 között lehet.");
            return ValidationProblem(ModelState);
        }

        var result = await _db.Bookings
            .Where(x => x.Status != BookingStatuses.Cancelled)
            .GroupBy(x => new { x.GuestId, x.Guest.Name })
            .Select(g => new TopGuestDto
            {
                GuestId = g.Key.GuestId,
                GuestName = g.Key.Name,
                BookingCount = g.Count(),
                TotalSpent = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(x => x.BookingCount)
            .ThenBy(x => x.GuestName)
            .Take(count)
            .ToListAsync();

        return Ok(result);
    }
}