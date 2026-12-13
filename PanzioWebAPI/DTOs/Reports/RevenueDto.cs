namespace PanzioWebAPI.DTOs.Reports
{
    public class RevenueDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
