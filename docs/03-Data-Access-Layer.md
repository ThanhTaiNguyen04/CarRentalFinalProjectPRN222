# 3️⃣ DATA ACCESS LAYER IMPLEMENTATION

## 📋 Mục Lục
- [Overview](#overview)
- [Entity Models](#entity-models)
- [DbContext Configuration](#dbcontext-configuration)
- [Repository Pattern](#repository-pattern)
- [Database Migrations](#database-migrations)
- [Testing](#testing)

---

## 🎯 OVERVIEW

### Layer Responsibilities
✅ Quản lý kết nối database  
✅ Define entity models (mapping với tables)  
✅ Implement Repository Pattern  
✅ Handle CRUD operations  
✅ Query optimization  

### Technologies
- **Entity Framework Core 8.0**
- **Repository Pattern**
- **Unit of Work Pattern** (optional)

---

## 📦 ENTITY MODELS

### 1. User Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/User.cs`

```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(20)]
        [Phone]
        public string? PhoneNumber { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(50)]
        public string? DriverLicenseNumber { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "Customer";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [MaxLength(255)]
        public string? Avatar { get; set; }

        // Navigation properties
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
```

### 2. CarCategory Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/CarCategory.cs`

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("CarCategories")]
    public class CarCategory
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        [MaxLength(255)]
        public string? IconUrl { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
```

### 3. Car Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/Car.cs`

```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("Cars")]
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        [MaxLength(30)]
        public string? Color { get; set; }

        [Required]
        [MaxLength(20)]
        public string LicensePlate { get; set; } = string.Empty;

        [Required]
        public int SeatingCapacity { get; set; }

        [MaxLength(20)]
        public string? TransmissionType { get; set; }

        [MaxLength(20)]
        public string? FuelType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Mileage { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DailyRate { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Available";

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? Features { get; set; } // JSON format

        [MaxLength(255)]
        public string? MainImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CategoryId")]
        public virtual CarCategory? Category { get; set; }

        public virtual ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    }
}
```

### 4. CarImage Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/CarImage.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("CarImages")]
    public class CarImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        public int CarId { get; set; }

        [Required]
        [MaxLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsPrimary { get; set; } = false;

        public int DisplayOrder { get; set; } = 0;

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("CarId")]
        public virtual Car? Car { get; set; }
    }
}
```

### 5. Booking Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/Booking.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("Bookings")]
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int CarId { get; set; }

        [Required]
        [MaxLength(20)]
        public string BookingCode { get; set; } = string.Empty;

        [Required]
        public DateTime PickupDate { get; set; }

        [Required]
        public DateTime ReturnDate { get; set; }

        [Required]
        [MaxLength(255)]
        public string PickupLocation { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string ReturnLocation { get; set; } = string.Empty;

        [Required]
        public int TotalDays { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DailyRate { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        public decimal TaxAmount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("CarId")]
        public virtual Car? Car { get; set; }

        public virtual Payment? Payment { get; set; }
        public virtual Review? Review { get; set; }
    }
}
```

### 6. Payment Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/Payment.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("Payments")]
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        [MaxLength(20)]
        public string PaymentCode { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? PaymentMethod { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [MaxLength(100)]
        public string? TransactionId { get; set; }

        public DateTime? PaymentDate { get; set; }

        [MaxLength(255)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("BookingId")]
        public virtual Booking? Booking { get; set; }
    }
}
```

### 7. Review Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/Review.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("Reviews")]
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int CarId { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("BookingId")]
        public virtual Booking? Booking { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("CarId")]
        public virtual Car? Car { get; set; }
    }
}
```

### 8. Notification Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/Notification.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Message { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Type { get; set; }

        public bool IsRead { get; set; } = false;

        public int? RelatedEntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}
```

### 9. MaintenanceRecord Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/MaintenanceRecord.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("MaintenanceRecords")]
    public class MaintenanceRecord
    {
        [Key]
        public int MaintenanceId { get; set; }

        [Required]
        public int CarId { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaintenanceType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Cost { get; set; }

        [Required]
        public DateTime MaintenanceDate { get; set; }

        public DateTime? NextMaintenanceDate { get; set; }

        [MaxLength(100)]
        public string? PerformedBy { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Scheduled";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("CarId")]
        public virtual Car? Car { get; set; }
    }
}
```

### 10. DiscountCode Entity

**File:** `src/CarRentalSystem.DataAccess/Entities/DiscountCode.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.DataAccess.Entities
{
    [Table("DiscountCodes")]
    public class DiscountCode
    {
        [Key]
        public int DiscountId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        [MaxLength(20)]
        public string? DiscountType { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal MinBookingAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MaxDiscountAmount { get; set; }

        [Required]
        public DateTime ValidFrom { get; set; }

        [Required]
        public DateTime ValidTo { get; set; }

        public int? UsageLimit { get; set; }

        public int UsedCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
```

---

## 🗄️ DBCONTEXT CONFIGURATION

### CarRentalDbContext

**File:** `src/CarRentalSystem.DataAccess/Data/CarRentalDbContext.cs`

```csharp
using CarRentalSystem.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.DataAccess.Data
{
    public class CarRentalDbContext : DbContext
    {
        public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options)
            : base(options)
        {
        }

        // DbSets - Represent tables
        public DbSet<User> Users { get; set; }
        public DbSet<CarCategory> CarCategories { get; set; }
        public DbSet<Car> Cars { get; set; }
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

            // Configure entity relationships
            ConfigureRelationships(modelBuilder);

            // Configure indexes
            ConfigureIndexes(modelBuilder);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            // Car -> CarCategory (Many-to-One)
            modelBuilder.Entity<Car>()
                .HasOne(c => c.Category)
                .WithMany(cc => cc.Cars)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // CarImage -> Car (Many-to-One, Cascade Delete)
            modelBuilder.Entity<CarImage>()
                .HasOne(ci => ci.Car)
                .WithMany(c => c.CarImages)
                .HasForeignKey(ci => ci.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> User (Many-to-One)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking -> Car (Many-to-One)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Car)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment -> Booking (One-to-One)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review -> Booking (One-to-One)
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Booking)
                .WithOne(b => b.Review)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review -> User (Many-to-One)
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review -> Car (Many-to-One)
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Car)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Notification -> User (Many-to-One)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // MaintenanceRecord -> Car (Many-to-One)
            modelBuilder.Entity<MaintenanceRecord>()
                .HasOne(mr => mr.Car)
                .WithMany(c => c.MaintenanceRecords)
                .HasForeignKey(mr => mr.CarId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            // Users indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Cars indexes
            modelBuilder.Entity<Car>()
                .HasIndex(c => c.LicensePlate)
                .IsUnique();

            modelBuilder.Entity<Car>()
                .HasIndex(c => c.Status);

            modelBuilder.Entity<Car>()
                .HasIndex(c => c.CategoryId);

            // Bookings indexes
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingCode)
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.UserId);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.CarId);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.Status);

            // Notifications indexes
            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.IsRead });
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Car Categories
            modelBuilder.Entity<CarCategory>().HasData(
                new CarCategory
                {
                    CategoryId = 1,
                    CategoryName = "Economy",
                    Description = "Budget-friendly cars for everyday use",
                    IconUrl = "/images/icons/economy.svg",
                    DisplayOrder = 1,
                    IsActive = true
                },
                new CarCategory
                {
                    CategoryId = 2,
                    CategoryName = "SUV",
                    Description = "Spacious vehicles perfect for families",
                    IconUrl = "/images/icons/suv.svg",
                    DisplayOrder = 2,
                    IsActive = true
                },
                new CarCategory
                {
                    CategoryId = 3,
                    CategoryName = "Luxury",
                    Description = "Premium cars for a sophisticated experience",
                    IconUrl = "/images/icons/luxury.svg",
                    DisplayOrder = 3,
                    IsActive = true
                },
                new CarCategory
                {
                    CategoryId = 4,
                    CategoryName = "Sports",
                    Description = "High-performance vehicles for enthusiasts",
                    IconUrl = "/images/icons/sports.svg",
                    DisplayOrder = 4,
                    IsActive = true
                },
                new CarCategory
                {
                    CategoryId = 5,
                    CategoryName = "Van",
                    Description = "Large capacity vehicles for groups",
                    IconUrl = "/images/icons/van.svg",
                    DisplayOrder = 5,
                    IsActive = true
                }
            );

            // Seed Admin User (Password: Admin@123)
            // Note: In production, hash this properly with BCrypt
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Email = "admin@carrental.com",
                    PasswordHash = "$2a$11$xYzQ9vK8mN4pL6wR2tE5uO.3sJ7vB9nX1cM5dF6gH8jK0lN2mO4pQ",
                    FullName = "System Administrator",
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1),
                    UpdatedAt = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}
```

---

## 🔄 REPOSITORY PATTERN

### Generic Repository Interface

**File:** `src/CarRentalSystem.DataAccess/Repositories/Interfaces/IRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CarRentalSystem.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Generic repository interface for common CRUD operations
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    public interface IRepository<T> where T : class
    {
        // Read operations
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        
        // Write operations
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(T entity);
        
        // Additional operations
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> GetPagedAsync(int pageNumber, int pageSize);
    }
}
```

### Generic Repository Implementation

**File:** `src/CarRentalSystem.DataAccess/Repositories/Implementations/Repository.cs`

```csharp
using CarRentalSystem.DataAccess.Data;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CarRentalSystem.DataAccess.Repositories.Implementations
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly CarRentalDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(CarRentalDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public virtual async Task<bool> DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            if (predicate == null)
                return await _dbSet.CountAsync();
            
            return await _dbSet.CountAsync(predicate);
        }

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public virtual async Task<IEnumerable<T>> GetPagedAsync(int pageNumber, int pageSize)
        {
            return await _dbSet
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
```

### Specific Repository: ICarRepository

**File:** `src/CarRentalSystem.DataAccess/Repositories/Interfaces/ICarRepository.cs`

```csharp
using CarRentalSystem.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.DataAccess.Repositories.Interfaces
{
    public interface ICarRepository : IRepository<Car>
    {
        Task<IEnumerable<Car>> GetAvailableCarsAsync(DateTime pickupDate, DateTime returnDate, int? categoryId = null);
        Task<IEnumerable<Car>> GetCarsByCategoryAsync(int categoryId);
        Task<IEnumerable<Car>> SearchCarsAsync(string searchTerm);
        Task<Car?> GetCarWithDetailsAsync(int carId);
        Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate);
        Task<IEnumerable<Car>> GetTopRentedCarsAsync(int count = 5);
        Task<Dictionary<string, int>> GetCarStatusDistributionAsync();
    }
}
```

### CarRepository Implementation

**File:** `src/CarRentalSystem.DataAccess/Repositories/Implementations/CarRepository.cs`

```csharp
using CarRentalSystem.DataAccess.Data;
using CarRentalSystem.DataAccess.Entities;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.DataAccess.Repositories.Implementations
{
    public class CarRepository : Repository<Car>, ICarRepository
    {
        public CarRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Car>> GetAvailableCarsAsync(DateTime pickupDate, DateTime returnDate, int? categoryId = null)
        {
            var query = _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Status == "Available" && c.IsActive);

            if (categoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            // Get cars that have overlapping bookings
            var bookedCarIds = await _context.Bookings
                .Where(b => b.Status == "Confirmed" || b.Status == "InProgress")
                .Where(b => (pickupDate <= b.ReturnDate && returnDate >= b.PickupDate))
                .Select(b => b.CarId)
                .ToListAsync();

            // Exclude booked cars
            query = query.Where(c => !bookedCarIds.Contains(c.CarId));

            return await query.OrderBy(c => c.DailyRate).ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetCarsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.CategoryId == categoryId && c.IsActive)
                .OrderBy(c => c.Brand)
                .ThenBy(c => c.Model)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> SearchCarsAsync(string searchTerm)
        {
            searchTerm = searchTerm.ToLower();
            
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.IsActive && 
                    (c.Brand.ToLower().Contains(searchTerm) || 
                     c.Model.ToLower().Contains(searchTerm) ||
                     c.Category!.CategoryName.ToLower().Contains(searchTerm)))
                .ToListAsync();
        }

        public async Task<Car?> GetCarWithDetailsAsync(int carId)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Include(c => c.Reviews)
                    .ThenInclude(r => r.User)
                .Include(c => c.MaintenanceRecords)
                .FirstOrDefaultAsync(c => c.CarId == carId);
        }

        public async Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate)
        {
            var hasOverlap = await _context.Bookings
                .AnyAsync(b => b.CarId == carId &&
                    (b.Status == "Confirmed" || b.Status == "InProgress") &&
                    (pickupDate <= b.ReturnDate && returnDate >= b.PickupDate));

            return !hasOverlap;
        }

        public async Task<IEnumerable<Car>> GetTopRentedCarsAsync(int count = 5)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    Car = c,
                    RentalCount = c.Bookings.Count(b => b.Status == "Completed")
                })
                .OrderByDescending(x => x.RentalCount)
                .Take(count)
                .Select(x => x.Car)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetCarStatusDistributionAsync()
        {
            return await _dbSet
                .Where(c => c.IsActive)
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);
        }
    }
}
```

### IBookingRepository

**File:** `src/CarRentalSystem.DataAccess/Repositories/Interfaces/IBookingRepository.cs`

```csharp
using CarRentalSystem.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.DataAccess.Repositories.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId);
        Task<IEnumerable<Booking>> GetBookingsByStatusAsync(string status);
        Task<Booking?> GetBookingWithDetailsAsync(int bookingId);
        Task<Booking?> GetBookingByCodeAsync(string bookingCode);
        Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, int>> GetBookingStatisticsByStatusAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
    }
}
```

### BookingRepository Implementation

**File:** `src/CarRentalSystem.DataAccess/Repositories/Implementations/BookingRepository.cs`

```csharp
using CarRentalSystem.DataAccess.Data;
using CarRentalSystem.DataAccess.Entities;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.DataAccess.Repositories.Implementations
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId)
        {
            return await _dbSet
                .Include(b => b.Car)
                    .ThenInclude(c => c!.Category)
                .Include(b => b.Payment)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByStatusAsync(string status)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                .Include(b => b.Payment)
                .Where(b => b.Status == status)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(int bookingId)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                    .ThenInclude(c => c!.Category)
                .Include(b => b.Car)
                    .ThenInclude(c => c!.CarImages)
                .Include(b => b.Payment)
                .Include(b => b.Review)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async Task<Booking?> GetBookingByCodeAsync(string bookingCode)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                .Where(b => b.CreatedAt >= startDate && b.CreatedAt <= endDate)
                .OrderBy(b => b.PickupDate)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetBookingStatisticsByStatusAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(b => b.CreatedAt >= startDate && b.CreatedAt <= endDate)
                .GroupBy(b => b.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(b => b.CreatedAt >= startDate && b.CreatedAt <= endDate 
                    && b.Status != "Cancelled")
                .SumAsync(b => b.TotalAmount);
        }
    }
}
```

---

## 🔄 DATABASE MIGRATIONS

### Create Initial Migration

```powershell
# Di chuyển đến Web project
cd "D:\PRN222\CarRentalSystem_FinalProject\src\CarRentalSystem.Web"

# Create initial migration
dotnet ef migrations add InitialCreate --project ../CarRentalSystem.DataAccess --startup-project .

# Update database
dotnet ef database update --project ../CarRentalSystem.DataAccess --startup-project .
```

### Register DbContext in Program.cs

**File:** `src/CarRentalSystem.Web/Program.cs`

```csharp
using CarRentalSystem.DataAccess.Data;
using CarRentalSystem.DataAccess.Repositories.Implementations;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages();

// Configure DbContext
builder.Services.AddDbContext<CarRentalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("CarRentalSystem.DataAccess")
    ));

// Register Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
```

---

## ✅ TESTING

### Test Repository

Tạo test page để verify repositories:

**File:** `src/CarRentalSystem.Web/Pages/Test.cshtml.cs`

```csharp
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace CarRentalSystem.Web.Pages
{
    public class TestModel : PageModel
    {
        private readonly ICarRepository _carRepository;
        private readonly IBookingRepository _bookingRepository;

        public TestModel(ICarRepository carRepository, IBookingRepository bookingRepository)
        {
            _carRepository = carRepository;
            _bookingRepository = bookingRepository;
        }

        public int TotalCars { get; set; }
        public int TotalBookings { get; set; }
        public string Message { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            try
            {
                TotalCars = await _carRepository.CountAsync();
                TotalBookings = await _bookingRepository.CountAsync();
                Message = "Database connection successful!";
            }
            catch (Exception ex)
            {
                Message = $"Error: {ex.Message}";
            }
        }
    }
}
```

**File:** `src/CarRentalSystem.Web/Pages/Test.cshtml`

```html
@page
@model TestModel
@{
    ViewData["Title"] = "Database Test";
}

<div class="container mt-5">
    <h1>Database Connection Test</h1>
    <hr />
    
    <div class="alert alert-info">
        <h4>@Model.Message</h4>
        <p>Total Cars: @Model.TotalCars</p>
        <p>Total Bookings: @Model.TotalBookings</p>
    </div>
</div>
```

### Run and Test

```powershell
cd "D:\PRN222\CarRentalSystem_FinalProject\src\CarRentalSystem.Web"
dotnet run
```

Navigate to: `https://localhost:7001/Test`

---

## 📝 CHECKLIST

- [ ] ✅ All 10 entity models created
- [ ] ✅ DbContext configured with relationships
- [ ] ✅ Generic Repository implemented
- [ ] ✅ CarRepository with specific methods
- [ ] ✅ BookingRepository implemented
- [ ] ✅ DbContext registered in DI container
- [ ] ✅ Migration created successfully
- [ ] ✅ Database updated
- [ ] ✅ Test page shows correct data
- [ ] ✅ No compilation errors

---

## 🎯 TIẾP THEO

👉 **[04-Business-Logic-Layer.md](./04-Business-Logic-Layer.md)** - Implement Services, DTOs, và Business Logic

---

**Estimated Time:** 2-3 giờ  
**Difficulty:** ⭐⭐⭐ Medium-Hard

💡 **Tip:** Test từng repository sau khi implement để đảm bảo queries hoạt động đúng!
