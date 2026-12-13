using System.ComponentModel.DataAnnotations;

namespace PanzioWebAPI.Dtos;

public class RoomDto
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public bool IsActive { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
}

public class SaveRoomDto
{
    [Required(ErrorMessage = "A szobaszám megadása kötelező.")] 
    [StringLength(10, ErrorMessage = "A szobaszám legfeljebb 10 karakter lehet.")]
    public string Number { get; set; } = string.Empty;

    [Range(-2, 50, ErrorMessage = "Az emelet -2 és 50 között lehet.")]
    public int Floor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A szobatípus azonosítója kötelező.")]
    public int RoomTypeId { get; set; }

    public bool IsActive { get; set; } = true;
}