using System.ComponentModel.DataAnnotations;

namespace PanzioWebAPI.DTOs.Queries
{
    public class AvailableRoomQueryDto
    {
        [Required(ErrorMessage = "Az érkezés napja kötelező.")]
        public DateOnly? CheckIn { get; set; }

        [Required(ErrorMessage = "A távozás napja kötelező.")]
        public DateOnly? CheckOut { get; set; }

        [Range(1, 10, ErrorMessage = "A vendégek száma 1 és 10 között lehet.")]
        public int Guests { get; set; } = 1;

        public string SortBy { get; set; } = "number";
        public string SortDirection { get; set; } = "asc";

        [Range(1, int.MaxValue, ErrorMessage = "Az oldalszám legalább 1 kell legyen.")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Az oldalméret 1 és 100 között lehet.")]
        public int PageSize { get; set; } = 10;
    }
}
