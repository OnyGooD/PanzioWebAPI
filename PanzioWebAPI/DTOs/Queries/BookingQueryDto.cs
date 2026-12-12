using System.ComponentModel.DataAnnotations;

namespace PanzioWebAPI.DTOs.Queries
{
    public class BookingQueryDto
    {
        public DateOnly? From { get; set; }
        public DateOnly? To { get; set; }
        public string? Status { get; set; }
        public int? GuestId { get; set; }
        public string SortBy { get; set; } = "checkIn";
        public string SortDirection { get; set; } = "desc";

        [Range(1, int.MaxValue, ErrorMessage = "Az oldalszám legalább 1 kell legyen.")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Az oldalméret 1 és 100 között lehet.")]
        public int PageSize { get; set; } = 10;
    }
}
