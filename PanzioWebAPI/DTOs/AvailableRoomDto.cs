namespace PanzioWebAPI.DTOs
{
    public class AvailableRoomDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public int Floor { get; set; }
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public int Nights { get; set; }
        public decimal TotalPrice { get; set; }
    }
}