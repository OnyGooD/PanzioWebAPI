namespace PanzioWebAPI.DTOs.Reports
{
    public class RoomRatingDto
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int ReviewCount { get; set; }
        public double AverageRating { get; set; }
    }
}
