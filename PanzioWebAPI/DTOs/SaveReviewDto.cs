using System.ComponentModel.DataAnnotations;

namespace PanzioWebAPI.DTOs
{
    public class SaveReviewDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A foglalás azonosítója kötelező.")]
        public int BookingId { get; set; }

        [Range(1, 5, ErrorMessage = "Az értékelés 1 és 5 közötti lehet.")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "A vélemény legfeljebb 1000 karakter lehet.")]
        public string? Comment { get; set; }
    }
}