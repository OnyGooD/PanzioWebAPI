using Microsoft.EntityFrameworkCore;
using PanzioWebAPI.Models;

namespace PanzioWebAPI.Data;

public class PanzioDbContext : DbContext
{
    public PanzioDbContext(DbContextOptions<PanzioDbContext> options) : base(options)
    {
    }

    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.Property(x => x.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.PricePerNight).HasConversion<double>();
            entity.Property(x => x.Description).HasMaxLength(500);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_RoomType_Capacity", "\"Capacity\" BETWEEN 1 AND 10");
                t.HasCheckConstraint("CK_RoomType_PricePerNight", "\"PricePerNight\" > 0");
            });

            entity.HasMany(x => x.Rooms)
                .WithOne(x => x.RoomType)
                .HasForeignKey(x => x.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.Property(x => x.Number).IsRequired().HasMaxLength(10);
            entity.HasIndex(x => x.Number).IsUnique();

            entity.HasMany(x => x.Bookings)
                .WithOne(x => x.Room)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Guest>(entity =>
        {
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(200).UseCollation("NOCASE");
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Phone).HasMaxLength(30);

            entity.HasMany(x => x.Bookings)
                .WithOne(x => x.Guest)
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(x => x.Status).IsRequired().HasMaxLength(20);
            entity.Property(x => x.TotalPrice).HasConversion<double>();
            entity.HasIndex(x => new { x.RoomId, x.CheckIn, x.CheckOut });

            var allowedStatuses = string.Join(", ", BookingStatuses.All.Select(s => $"'{s}'"));

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Booking_Dates", "\"CheckOut\" > \"CheckIn\"");
                t.HasCheckConstraint("CK_Booking_NumberOfGuests", "\"NumberOfGuests\" >= 1");
                t.HasCheckConstraint("CK_Booking_TotalPrice", "\"TotalPrice\" >= 0");
                t.HasCheckConstraint("CK_Booking_Status", $"\"Status\" IN ({allowedStatuses})");
            });

            entity.HasOne(x => x.Review)
                .WithOne(x => x.Booking)
                .HasForeignKey<Review>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.Property(x => x.Comment).HasMaxLength(1000);
            entity.HasIndex(x => x.BookingId).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Review_Rating", "\"Rating\" BETWEEN 1 AND 5");
            });
        });
        SeedData.Seed(modelBuilder);
    }
}