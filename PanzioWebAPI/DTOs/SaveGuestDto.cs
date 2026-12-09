using System.ComponentModel.DataAnnotations;

namespace PanzioWebAPI.DTOs
{
    public class SaveGuestDto
    {
        [Required(ErrorMessage = "A név megadása kötelező.")]
        [StringLength(100, ErrorMessage = "A név legfeljebb 100 karakter lehet.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Az e-mail cím megadása kötelező.")]
        [EmailAddress(ErrorMessage = "Az e-mail cím formátuma hibás.")]
        [StringLength(200, ErrorMessage = "Az e-mail cím legfeljebb 200 karakter lehet.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "A telefonszám legfeljebb 30 karakter lehet.")]
        public string? Phone { get; set; }
    }
}
