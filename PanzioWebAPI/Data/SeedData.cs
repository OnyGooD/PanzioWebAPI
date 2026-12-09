using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Models;

namespace PanzioWebAPI.Data;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomType>().HasData(
            new RoomType { Id = 1, Name = "Egyágyas", Capacity = 1, PricePerNight = 12000m, Description = "Kényelmes egyágyas szoba egy főre." },
            new RoomType { Id = 2, Name = "Családi", Capacity = 4, PricePerNight = 25000m, Description = "Tágas szoba családoknak, két külön hálótérrel." },
            new RoomType { Id = 3, Name = "Apartman", Capacity = 6, PricePerNight = 40000m, Description = "Különálló nappalis apartman teraszkijárattal." });

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Number = "101", Floor = 1, RoomTypeId = 1, IsActive = true },
            new Room { Id = 2, Number = "102", Floor = 1, RoomTypeId = 1, IsActive = true },
            new Room { Id = 3, Number = "103", Floor = 1, RoomTypeId = 2, IsActive = true },
            new Room { Id = 4, Number = "201", Floor = 2, RoomTypeId = 2, IsActive = true },
            new Room { Id = 5, Number = "202", Floor = 2, RoomTypeId = 2, IsActive = true },
            new Room { Id = 6, Number = "203", Floor = 2, RoomTypeId = 1, IsActive = false },
            new Room { Id = 7, Number = "301", Floor = 3, RoomTypeId = 3, IsActive = true },
            new Room { Id = 8, Number = "302", Floor = 3, RoomTypeId = 3, IsActive = true });

        modelBuilder.Entity<Guest>().HasData(
            new Guest { Id = 1, Name = "Kovács Anna", Email = "kovacs.anna@example.com", Phone = "+36301234567", RegisteredAt = new DateTime(2025, 1, 10, 9, 0, 0) },
            new Guest { Id = 2, Name = "Nagy Péter", Email = "nagy.peter@example.com", Phone = "+36202345678", RegisteredAt = new DateTime(2025, 2, 3, 14, 30, 0) },
            new Guest { Id = 3, Name = "Szabó Eszter", Email = "szabo.eszter@example.com", Phone = null, RegisteredAt = new DateTime(2025, 3, 15, 11, 0, 0) },
            new Guest { Id = 4, Name = "Tóth Gábor", Email = "toth.gabor@example.com", Phone = "+36709876543", RegisteredAt = new DateTime(2025, 4, 22, 16, 45, 0) },
            new Guest { Id = 5, Name = "Horváth Lilla", Email = "horvath.lilla@example.com", Phone = "+36301112233", RegisteredAt = new DateTime(2025, 5, 30, 8, 15, 0) });

        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, GuestId = 1, RoomId = 1, CheckIn = new DateOnly(2026, 6, 1), CheckOut = new DateOnly(2026, 6, 4), NumberOfGuests = 1, Status = BookingStatuses.CheckedOut, TotalPrice = 36000m, CreatedAt = new DateTime(2026, 5, 10, 10, 0, 0) },
            new Booking { Id = 2, GuestId = 2, RoomId = 3, CheckIn = new DateOnly(2026, 6, 5), CheckOut = new DateOnly(2026, 6, 10), NumberOfGuests = 3, Status = BookingStatuses.CheckedOut, TotalPrice = 125000m, CreatedAt = new DateTime(2026, 5, 12, 12, 30, 0) },
            new Booking { Id = 3, GuestId = 3, RoomId = 7, CheckIn = new DateOnly(2026, 6, 15), CheckOut = new DateOnly(2026, 6, 18), NumberOfGuests = 5, Status = BookingStatuses.CheckedOut, TotalPrice = 120000m, CreatedAt = new DateTime(2026, 5, 20, 9, 15, 0) },
            new Booking { Id = 4, GuestId = 4, RoomId = 4, CheckIn = new DateOnly(2026, 7, 1), CheckOut = new DateOnly(2026, 7, 5), NumberOfGuests = 4, Status = BookingStatuses.CheckedOut, TotalPrice = 100000m, CreatedAt = new DateTime(2026, 6, 1, 15, 0, 0) },
            new Booking { Id = 5, GuestId = 5, RoomId = 2, CheckIn = new DateOnly(2026, 7, 10), CheckOut = new DateOnly(2026, 7, 12), NumberOfGuests = 1, Status = BookingStatuses.CheckedOut, TotalPrice = 24000m, CreatedAt = new DateTime(2026, 6, 15, 8, 0, 0) },
            new Booking { Id = 6, GuestId = 1, RoomId = 8, CheckIn = new DateOnly(2026, 12, 8), CheckOut = new DateOnly(2026, 12, 12), NumberOfGuests = 4, Status = BookingStatuses.CheckedIn, TotalPrice = 160000m, CreatedAt = new DateTime(2026, 11, 20, 10, 0, 0) },
            new Booking { Id = 7, GuestId = 2, RoomId = 5, CheckIn = new DateOnly(2026, 12, 20), CheckOut = new DateOnly(2026, 12, 27), NumberOfGuests = 4, Status = BookingStatuses.Confirmed, TotalPrice = 175000m, CreatedAt = new DateTime(2026, 11, 25, 13, 20, 0) },
            new Booking { Id = 8, GuestId = 3, RoomId = 1, CheckIn = new DateOnly(2026, 12, 15), CheckOut = new DateOnly(2026, 12, 17), NumberOfGuests = 1, Status = BookingStatuses.Pending, TotalPrice = 24000m, CreatedAt = new DateTime(2026, 12, 1, 17, 0, 0) },
            new Booking { Id = 9, GuestId = 4, RoomId = 3, CheckIn = new DateOnly(2026, 12, 22), CheckOut = new DateOnly(2026, 12, 29), NumberOfGuests = 2, Status = BookingStatuses.Cancelled, TotalPrice = 175000m, CreatedAt = new DateTime(2026, 11, 28, 11, 10, 0) },
            new Booking { Id = 10, GuestId = 5, RoomId = 7, CheckIn = new DateOnly(2027, 1, 5), CheckOut = new DateOnly(2027, 1, 8), NumberOfGuests = 3, Status = BookingStatuses.Confirmed, TotalPrice = 120000m, CreatedAt = new DateTime(2026, 12, 3, 9, 45, 0) });

        modelBuilder.Entity<Review>().HasData(
            new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Csendes, tiszta szoba, nagyon kedves személyzet.", CreatedAt = new DateTime(2026, 6, 5, 10, 0, 0) },
            new Review { Id = 2, BookingId = 2, Rating = 4, Comment = "Jó elhelyezés családnak, a reggeli kicsit kevés volt.", CreatedAt = new DateTime(2026, 6, 11, 18, 30, 0) },
            new Review { Id = 3, BookingId = 3, Rating = 5, Comment = "Gyönyörű apartman, a terasz fantasztikus.", CreatedAt = new DateTime(2026, 6, 19, 9, 0, 0) },
            new Review { Id = 4, BookingId = 4, Rating = 3, Comment = null, CreatedAt = new DateTime(2026, 7, 6, 20, 15, 0) });
    }
}