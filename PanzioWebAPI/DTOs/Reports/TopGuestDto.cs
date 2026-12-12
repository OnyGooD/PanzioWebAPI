namespace PanzioWebAPI.DTOs.Reports
{
    public class TopGuestDto
    {
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
