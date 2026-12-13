using System.ComponentModel.DataAnnotations;

namespace PanzioWebAPI.Dtos;

public class RoomTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public string? Description { get; set; }
}

public class SaveRoomTypeDto
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(50, ErrorMessage = "A név legfeljebb 50 karakter lehet.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "A kapacitás 1 és 10 között lehet.")]
    public int Capacity { get; set; }

    [Range(0.01, 10000000, ErrorMessage = "Az éjszakánkénti árnak pozitívnak kell lennie.")]
    public decimal PricePerNight { get; set; }

    [StringLength(500, ErrorMessage = "A leírás legfeljebb 500 karakter lehet.")]
    public string? Description { get; set; }
}