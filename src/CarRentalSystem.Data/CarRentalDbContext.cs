using CarRentalSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace CarRentalSystem.Data
{
    public class CarRentalDbContext : DbContext
    {
        public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<CarCategory> CarCategories { get; set; }
        public DbSet<CarImage> CarImages { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }
        public DbSet<DiscountCode> DiscountCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints

            // User relationships
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            // Car relationships
            modelBuilder.Entity<Car>(entity =>
            {
                entity.HasIndex(e => e.LicensePlate).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.DailyRate).HasPrecision(18, 2);
                entity.Property(e => e.Mileage).HasPrecision(18, 2);

                entity.HasOne(c => c.Category)
                    .WithMany(cat => cat.Cars)
                    .HasForeignKey(c => c.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Owner)
                    .WithMany(o => o.Cars)
                    .HasForeignKey(c => c.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Owner relationships
            modelBuilder.Entity<Owner>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Rating).HasPrecision(3, 2);
            });

            // CarImage relationships
            modelBuilder.Entity<CarImage>(entity =>
            {
                entity.HasOne(ci => ci.Car)
                    .WithMany(c => c.CarImages)
                    .HasForeignKey(ci => ci.CarId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Booking relationships
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasIndex(e => e.BookingCode).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.TotalCost).HasPrecision(18, 2);

                entity.HasOne(b => b.User)
                    .WithMany(u => u.Bookings)
                    .HasForeignKey(b => b.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Car)
                    .WithMany(c => c.Bookings)
                    .HasForeignKey(b => b.CarId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.DiscountCode)
                    .WithMany(dc => dc.Bookings)
                    .HasForeignKey(b => b.DiscountCodeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Payment relationships
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.Property(e => e.Amount).HasPrecision(18, 2);

                entity.HasOne(p => p.Booking)
                    .WithOne(b => b.Payment)
                    .HasForeignKey<Payment>(p => p.BookingId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Review relationships
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasOne(r => r.User)
                    .WithMany(u => u.Reviews)
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Car)
                    .WithMany(c => c.Reviews)
                    .HasForeignKey(r => r.CarId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Booking)
                    .WithMany(b => b.Reviews)
                    .HasForeignKey(r => r.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Notification relationships
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasOne(n => n.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // MaintenanceRecord relationships
            modelBuilder.Entity<MaintenanceRecord>(entity =>
            {
                entity.Property(e => e.Cost).HasPrecision(18, 2);

                entity.HasOne(m => m.Car)
                    .WithMany(c => c.MaintenanceRecords)
                    .HasForeignKey(m => m.CarId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // DiscountCode
            modelBuilder.Entity<DiscountCode>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.DiscountValue).HasPrecision(18, 2);
                entity.Property(e => e.MaxDiscountAmount).HasPrecision(18, 2);
                entity.Property(e => e.MinimumOrderAmount).HasPrecision(18, 2);
            });

            // Seed Data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Car Categories
            modelBuilder.Entity<CarCategory>().HasData(
                new CarCategory { CategoryId = 1, CategoryName = "Economy", Description = "Affordable and fuel-efficient cars" },
                new CarCategory { CategoryId = 2, CategoryName = "SUV", Description = "Spacious sport utility vehicles" },
                new CarCategory { CategoryId = 3, CategoryName = "Luxury", Description = "Premium and high-end vehicles" },
                new CarCategory { CategoryId = 4, CategoryName = "Sports", Description = "High-performance sports cars" }
            );

            // Seed Users (Password: Admin@123 hashed with BCrypt)
            // Note: In production, hash passwords properly with BCrypt.Net
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "Admin User",
                    Email = "admin@carrental.com",
                    PasswordHash = "$2a$11$LQKvjU8h8l8YvQHgXxH8Vu7Yd2M5w7vQKh3L8Y4Xq9w8h9t5L6Y7e", // Admin@123
                    PhoneNumber = "0123456789",
                    Address = "FPT University, Ho Chi Minh City",
                    Role = "Admin",
                    CreatedAt = DateTime.Now.AddMonths(-6)
                },
                new User
                {
                    UserId = 2,
                    FullName = "John Doe",
                    Email = "john.doe@example.com",
                    PasswordHash = "$2a$11$LQKvjU8h8l8YvQHgXxH8Vu7Yd2M5w7vQKh3L8Y4Xq9w8h9t5L6Y7e", // Admin@123
                    PhoneNumber = "0987654321",
                    Address = "123 Main Street, District 1",
                    DateOfBirth = new DateTime(1990, 5, 15),
                    DriverLicenseNumber = "B2-123456789",
                    Role = "Customer",
                    CreatedAt = DateTime.Now.AddMonths(-3)
                }
            );

            // Seed Cars
            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    CarId = 1,
                    Brand = "Toyota",
                    Model = "Camry",
                    Year = 2024,
                    Color = "White",
                    LicensePlate = "51A-12345",
                    SeatingCapacity = 5,
                    TransmissionType = "Automatic",
                    FuelType = "Petrol",
                    Mileage = 15000,
                    DailyRate = 800000,
                    Status = "Available",
                    Features = "[\"GPS\",\"Bluetooth\",\"Backup Camera\",\"Cruise Control\"]",
                    CategoryId = 1,
                    CreatedAt = DateTime.Now.AddMonths(-5)
                },
                new Car
                {
                    CarId = 2,
                    Brand = "Ford",
                    Model = "Everest",
                    Year = 2023,
                    Color = "Black",
                    LicensePlate = "51B-67890",
                    SeatingCapacity = 7,
                    TransmissionType = "Automatic",
                    FuelType = "Diesel",
                    Mileage = 25000,
                    DailyRate = 1200000,
                    Status = "Available",
                    Features = "[\"GPS\",\"Bluetooth\",\"4WD\",\"Leather Seats\"]",
                    CategoryId = 2,
                    CreatedAt = DateTime.Now.AddMonths(-4)
                },
                new Car
                {
                    CarId = 3,
                    Brand = "Mercedes",
                    Model = "E-Class",
                    Year = 2024,
                    Color = "Silver",
                    LicensePlate = "51C-11111",
                    SeatingCapacity = 5,
                    TransmissionType = "Automatic",
                    FuelType = "Petrol",
                    Mileage = 5000,
                    DailyRate = 2500000,
                    Status = "Available",
                    Features = "[\"GPS\",\"Bluetooth\",\"Sunroof\",\"Massage Seats\",\"Premium Sound\"]",
                    CategoryId = 3,
                    CreatedAt = DateTime.Now.AddMonths(-2)
                }
            );

            // Seed Discount Codes
            modelBuilder.Entity<DiscountCode>().HasData(
                new DiscountCode
                {
                    DiscountCodeId = 1,
                    Code = "WELCOME10",
                    Description = "10% off for new customers",
                    DiscountType = "Percentage",
                    DiscountValue = 10,
                    MaxDiscountAmount = 500000,
                    MinimumOrderAmount = 1000000,
                    ValidFrom = DateTime.Now.AddMonths(-1),
                    ValidTo = DateTime.Now.AddMonths(6),
                    IsActive = true,
                    CreatedAt = DateTime.Now.AddMonths(-1)
                },
                new DiscountCode
                {
                    DiscountCodeId = 2,
                    Code = "SUMMER2024",
                    Description = "Summer special discount",
                    DiscountType = "FixedAmount",
                    DiscountValue = 200000,
                    MinimumOrderAmount = 2000000,
                    ValidFrom = DateTime.Now,
                    ValidTo = DateTime.Now.AddMonths(3),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );
        }
    }
}
