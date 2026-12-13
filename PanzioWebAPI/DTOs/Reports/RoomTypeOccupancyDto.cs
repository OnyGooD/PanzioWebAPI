namespace PanzioWebAPI.DTOs.Reports
{
    public class RoomTypeOccupancyDto
    {
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int ActiveRooms { get; set; }
        public int BookedRooms { get; set; }
        public int BookingCount { get; set; }
        public double OccupancyPercent { get; set; }
    }
}
