namespace PanzioWebAPI.Models;

public class Booking
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
    public string Status { get; set; } = BookingStatuses.Pending;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guest Guest { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public Review? Review { get; set; }
}