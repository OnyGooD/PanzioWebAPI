using System.ComponentModel.DataAnnotations;

namespace PanzioWebAPI.DTOs
{
    public class SaveBookingDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A vendég azonosítója kötelező.")]
        public int GuestId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A szoba azonosítója kötelező.")]
        public int RoomId { get; set; }

        public DateOnly CheckIn { get; set; }

        public DateOnly CheckOut { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A vendégek száma legalább 1 kell legyen.")]
        public int NumberOfGuests { get; set; }
    }
}