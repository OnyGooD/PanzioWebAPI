using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PanzioWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "kovacs.anna@example.com", "Kovács Anna", "+36301234567", new DateTime(2025, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "nagy.peter@example.com", "Nagy Péter", "+36202345678", new DateTime(2025, 2, 3, 14, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "szabo.eszter@example.com", "Szabó Eszter", null, new DateTime(2025, 3, 15, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "toth.gabor@example.com", "Tóth Gábor", "+36709876543", new DateTime(2025, 4, 22, 16, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "horvath.lilla@example.com", "Horváth Lilla", "+36301112233", new DateTime(2025, 5, 30, 8, 15, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 1, "Kényelmes egyágyas szoba egy főre.", "Egyágyas", 12000.0 },
                    { 2, 4, "Tágas szoba családoknak, két külön hálótérrel.", "Családi", 25000.0 },
                    { 3, 6, "Különálló nappalis apartman teraszkijárattal.", "Apartman", 40000.0 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "IsActive", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, "101", 1 },
                    { 2, 1, true, "102", 1 },
                    { 3, 1, true, "103", 2 },
                    { 4, 2, true, "201", 2 },
                    { 5, 2, true, "202", 2 },
                    { 6, 2, false, "203", 1 },
                    { 7, 3, true, "301", 3 },
                    { 8, 3, true, "302", 3 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 4), new DateTime(2026, 5, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1, "kijelentkezett", 36000.0 },
                    { 2, new DateOnly(2026, 6, 5), new DateOnly(2026, 6, 10), new DateTime(2026, 5, 12, 12, 30, 0, 0, DateTimeKind.Unspecified), 2, 3, 3, "kijelentkezett", 125000.0 },
                    { 3, new DateOnly(2026, 6, 15), new DateOnly(2026, 6, 18), new DateTime(2026, 5, 20, 9, 15, 0, 0, DateTimeKind.Unspecified), 3, 5, 7, "kijelentkezett", 120000.0 },
                    { 4, new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 5), new DateTime(2026, 6, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, 4, "kijelentkezett", 100000.0 },
                    { 5, new DateOnly(2026, 7, 10), new DateOnly(2026, 7, 12), new DateTime(2026, 6, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, 2, "kijelentkezett", 24000.0 },
                    { 6, new DateOnly(2026, 12, 8), new DateOnly(2026, 12, 12), new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 8, "bejelentkezett", 160000.0 },
                    { 7, new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 27), new DateTime(2026, 11, 25, 13, 20, 0, 0, DateTimeKind.Unspecified), 2, 4, 5, "megerősített", 175000.0 },
                    { 8, new DateOnly(2026, 12, 15), new DateOnly(2026, 12, 17), new DateTime(2026, 12, 1, 17, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, 1, "függő", 24000.0 },
                    { 9, new DateOnly(2026, 12, 22), new DateOnly(2026, 12, 29), new DateTime(2026, 11, 28, 11, 10, 0, 0, DateTimeKind.Unspecified), 4, 2, 3, "lemondott", 175000.0 },
                    { 10, new DateOnly(2027, 1, 5), new DateOnly(2027, 1, 8), new DateTime(2026, 12, 3, 9, 45, 0, 0, DateTimeKind.Unspecified), 5, 3, 7, "megerősített", 120000.0 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Csendes, tiszta szoba, nagyon kedves személyzet.", new DateTime(2026, 6, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 2, 2, "Jó elhelyezés családnak, a reggeli kicsit kevés volt.", new DateTime(2026, 6, 11, 18, 30, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 3, 3, "Gyönyörű apartman, a terasz fantasztikus.", new DateTime(2026, 6, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 4, 4, null, new DateTime(2026, 7, 6, 20, 15, 0, 0, DateTimeKind.Unspecified), 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
