# CAR RENTAL SYSTEM - IMPLEMENTATION GUIDE
## Hướng Dẫn Triển Khai Chi Tiết Step-by-Step

---

## 📚 MỤC LỤC

1. [Chuẩn Bị Môi Trường](#1-chuẩn-bị-môi-trường)
2. [Tạo Solution & Projects](#2-tạo-solution--projects)
3. [Setup Database](#3-setup-database)
4. [Implement Data Access Layer](#4-implement-data-access-layer)
5. [Implement Business Logic Layer](#5-implement-business-logic-layer)
6. [Implement Presentation Layer](#6-implement-presentation-layer)
7. [Implement SignalR](#7-implement-signalr)
8. [Testing & Debugging](#8-testing--debugging)

---

## 1. CHUẨN BỊ MÔI TRƯỜNG

### 1.1 Yêu Cầu Hệ Thống

```
✅ .NET 8.0 SDK
✅ Visual Studio 2022 (Version 17.8 hoặc mới hơn)
✅ SQL Server 2019 hoặc SQL Server Express
✅ SQL Server Management Studio (SSMS)
✅ Git for Windows
```

### 1.2 Kiểm Tra Cài Đặt

Mở PowerShell và chạy các lệnh sau:

```powershell
# Kiểm tra .NET SDK
dotnet --version
# Output mong đợi: 8.0.x

# Kiểm tra SQL Server
sqlcmd -S localhost -Q "SELECT @@VERSION"

# Kiểm tra Git
git --version
```

### 1.3 Cài Đặt Extensions cho Visual Studio

1. **C# Dev Kit**
2. **SQL Server (mssql)**
3. **GitLens** (Optional nhưng recommended)
4. **Live Share** (Để làm việc nhóm)

---

## 2. TẠO SOLUTION & PROJECTS

### 2.1 Tạo Solution Structure

Mở PowerShell và điều hướng đến thư mục làm việc:

```powershell
# Di chuyển đến thư mục dự án
cd "D:\PRN222\CarRentalSystem_FinalProject"

# Tạo solution
dotnet new sln -n CarRentalSystem

# Tạo thư mục src
New-Item -ItemType Directory -Path "src"
cd src
```

### 2.2 Tạo Data Access Layer

```powershell
# Tạo project Data Access
dotnet new classlib -n CarRentalSystem.DataAccess -f net8.0

# Add vào solution
cd ..
dotnet sln add src/CarRentalSystem.DataAccess/CarRentalSystem.DataAccess.csproj

# Thêm các packages cần thiết
cd src/CarRentalSystem.DataAccess
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
```

### 2.3 Tạo Business Logic Layer

```powershell
cd ..
# Tạo project Services
dotnet new classlib -n CarRentalSystem.Services -f net8.0

# Add vào solution
cd ..
dotnet sln add src/CarRentalSystem.Services/CarRentalSystem.Services.csproj

# Add reference đến DataAccess
cd src/CarRentalSystem.Services
dotnet add reference ../CarRentalSystem.DataAccess/CarRentalSystem.DataAccess.csproj

# Thêm packages
dotnet add package AutoMapper --version 13.0.1
dotnet add package FluentValidation --version 11.9.0
```

### 2.4 Tạo Common Library

```powershell
cd ..
dotnet new classlib -n CarRentalSystem.Common -f net8.0

cd ..
dotnet sln add src/CarRentalSystem.Common/CarRentalSystem.Common.csproj
```

### 2.5 Tạo Web Application (Razor Pages)

```powershell
cd src
dotnet new webapp -n CarRentalSystem.Web -f net8.0

cd ..
dotnet sln add src/CarRentalSystem.Web/CarRentalSystem.Web.csproj

# Add references
cd src/CarRentalSystem.Web
dotnet add reference ../CarRentalSystem.Services/CarRentalSystem.Services.csproj
dotnet add reference ../CarRentalSystem.Common/CarRentalSystem.Common.csproj

# Thêm packages
dotnet add package Microsoft.AspNetCore.SignalR.Client --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
```

### 2.6 Cấu Trúc Thư Mục Sau Khi Tạo Xong

```
CarRentalSystem/
├── CarRentalSystem.sln
└── src/
    ├── CarRentalSystem.Common/
    │   ├── Constants/
    │   ├── Enums/
    │   ├── Extensions/
    │   └── Helpers/
    ├── CarRentalSystem.DataAccess/
    │   ├── Data/
    │   ├── Entities/
    │   ├── Repositories/
    │   │   ├── Interfaces/
    │   │   └── Implementations/
    │   └── Configurations/
    ├── CarRentalSystem.Services/
    │   ├── DTOs/
    │   ├── Interfaces/
    │   ├── Implementations/
    │   ├── Validators/
    │   └── Mappings/
    └── CarRentalSystem.Web/
        ├── Pages/
        ├── wwwroot/
        ├── Hubs/
        └── Filters/
```

---

## 3. SETUP DATABASE

### 3.1 Tạo Database Script

Tạo file `DatabaseSetup.sql` trong thư mục `scripts`:

```powershell
New-Item -ItemType Directory -Path "scripts"
New-Item -ItemType File -Path "scripts/DatabaseSetup.sql"
```

Copy nội dung SQL schema từ tài liệu chính vào file này.

### 3.2 Chạy Database Script

**Option 1: Sử dụng SSMS**
1. Mở SQL Server Management Studio
2. Connect đến SQL Server (localhost hoặc .\SQLEXPRESS)
3. File > Open > File... chọn `DatabaseSetup.sql`
4. Click Execute (F5)

**Option 2: Sử dụng Command Line**

```powershell
sqlcmd -S localhost -i "scripts/DatabaseSetup.sql"
```

### 3.3 Verify Database

```sql
-- Kiểm tra các tables đã được tạo
USE CarRentalDB;
GO

SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Kiểm tra sample data
SELECT * FROM CarCategories;
SELECT * FROM Users;
```

---

## 4. IMPLEMENT DATA ACCESS LAYER

### 4.1 Tạo Entity Models

**File: `src/CarRentalSystem.DataAccess/Entities/User.cs`**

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
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(20)]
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

**File: `src/CarRentalSystem.DataAccess/Entities/CarCategory.cs`**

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

**File: `src/CarRentalSystem.DataAccess/Entities/Car.cs`**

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

**File: `src/CarRentalSystem.DataAccess/Entities/Booking.cs`**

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

### 4.2 Tạo DbContext

**File: `src/CarRentalSystem.DataAccess/Data/CarRentalDbContext.cs`**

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

        // DbSets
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

            // Configure relationships
            modelBuilder.Entity<Car>()
                .HasOne(c => c.Category)
                .WithMany(cc => cc.Cars)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Car)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Booking)
                .WithOne(b => b.Review)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Car>()
                .HasIndex(c => c.LicensePlate)
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingCode)
                .IsUnique();

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<CarCategory>().HasData(
                new CarCategory { CategoryId = 1, CategoryName = "Economy", Description = "Budget-friendly cars", DisplayOrder = 1 },
                new CarCategory { CategoryId = 2, CategoryName = "SUV", Description = "Spacious vehicles", DisplayOrder = 2 },
                new CarCategory { CategoryId = 3, CategoryName = "Luxury", Description = "Premium cars", DisplayOrder = 3 },
                new CarCategory { CategoryId = 4, CategoryName = "Sports", Description = "High-performance vehicles", DisplayOrder = 4 }
            );

            // Seed Admin User (Password: Admin@123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Email = "admin@carrental.com",
                    PasswordHash = "$2a$11$xYzQ9vK8mN4pL6wR2tE5uO.3sJ7vB9nX1cM5dF6gH8jK0lN2mO4pQ", // BCrypt hash
                    FullName = "System Administrator",
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                }
            );
        }
    }
}
```

### 4.3 Tạo Generic Repository Pattern

**File: `src/CarRentalSystem.DataAccess/Repositories/Interfaces/IRepository.cs`**

```csharp
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CarRentalSystem.DataAccess.Repositories.Interfaces
{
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
    }
}
```

**File: `src/CarRentalSystem.DataAccess/Repositories/Implementations/Repository.cs`**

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
    }
}
```

### 4.4 Tạo Specific Repositories

**File: `src/CarRentalSystem.DataAccess/Repositories/Interfaces/ICarRepository.cs`**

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
    }
}
```

**File: `src/CarRentalSystem.DataAccess/Repositories/Implementations/CarRepository.cs`**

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

            // Exclude cars with overlapping bookings
            var bookedCarIds = await _context.Bookings
                .Where(b => b.Status == "Confirmed" || b.Status == "InProgress")
                .Where(b => (pickupDate <= b.ReturnDate && returnDate >= b.PickupDate))
                .Select(b => b.CarId)
                .ToListAsync();

            query = query.Where(c => !bookedCarIds.Contains(c.CarId));

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetCarsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.CategoryId == categoryId && c.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> SearchCarsAsync(string searchTerm)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.IsActive && 
                    (c.Brand.Contains(searchTerm) || 
                     c.Model.Contains(searchTerm) ||
                     c.Category!.CategoryName.Contains(searchTerm)))
                .ToListAsync();
        }

        public async Task<Car?> GetCarWithDetailsAsync(int carId)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Include(c => c.Reviews)
                    .ThenInclude(r => r.User)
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
    }
}
```

**File: `src/CarRentalSystem.DataAccess/Repositories/Interfaces/IBookingRepository.cs`**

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
    }
}
```

### 4.5 Cấu Hình Connection String

**File: `src/CarRentalSystem.Web/appsettings.json`**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CarRentalDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**File: `src/CarRentalSystem.Web/appsettings.Development.json`**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CarRentalDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

---

## 5. IMPLEMENT BUSINESS LOGIC LAYER

### 5.1 Tạo DTOs (Data Transfer Objects)

**File: `src/CarRentalSystem.Services/DTOs/CarDTO.cs`**

```csharp
namespace CarRentalSystem.Services.DTOs
{
    public class CarDTO
    {
        public int CarId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Color { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public int SeatingCapacity { get; set; }
        public string? TransmissionType { get; set; }
        public string? FuelType { get; set; }
        public decimal? Mileage { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<string>? Features { get; set; }
        public string? MainImageUrl { get; set; }
        public List<string>? ImageUrls { get; set; }
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }

    public class CreateCarDTO
    {
        public int CategoryId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Color { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public int SeatingCapacity { get; set; }
        public string? TransmissionType { get; set; }
        public string? FuelType { get; set; }
        public decimal DailyRate { get; set; }
        public string? Description { get; set; }
        public List<string>? Features { get; set; }
    }

    public class UpdateCarDTO
    {
        public int CarId { get; set; }
        public int CategoryId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Color { get; set; }
        public int SeatingCapacity { get; set; }
        public string? TransmissionType { get; set; }
        public string? FuelType { get; set; }
        public decimal? Mileage { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<string>? Features { get; set; }
    }
}
```

**File: `src/CarRentalSystem.Services/DTOs/BookingDTO.cs`**

```csharp
using System;

namespace CarRentalSystem.Services.DTOs
{
    public class BookingDTO
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public int CarId { get; set; }
        public string CarBrand { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public string CarImageUrl { get; set; } = string.Empty;
        public string BookingCode { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string PickupLocation { get; set; } = string.Empty;
        public string ReturnLocation { get; set; } = string.Empty;
        public int TotalDays { get; set; }
        public decimal DailyRate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBookingDTO
    {
        public int UserId { get; set; }
        public int CarId { get; set; }
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string PickupLocation { get; set; } = string.Empty;
        public string ReturnLocation { get; set; } = string.Empty;
        public string? DiscountCode { get; set; }
        public string? Notes { get; set; }
    }
}
```

### 5.2 Tạo Service Interfaces

**File: `src/CarRentalSystem.Services/Interfaces/ICarService.cs`**

```csharp
using CarRentalSystem.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface ICarService
    {
        Task<IEnumerable<CarDTO>> GetAllCarsAsync();
        Task<IEnumerable<CarDTO>> GetAvailableCarsAsync(DateTime pickupDate, DateTime returnDate, int? categoryId = null);
        Task<CarDTO?> GetCarByIdAsync(int carId);
        Task<CarDTO> CreateCarAsync(CreateCarDTO dto);
        Task<CarDTO> UpdateCarAsync(UpdateCarDTO dto);
        Task<bool> DeleteCarAsync(int carId);
        Task<IEnumerable<CarDTO>> SearchCarsAsync(string searchTerm);
        Task<IEnumerable<CarDTO>> GetCarsByCategoryAsync(int categoryId);
    }
}
```

**File: `src/CarRentalSystem.Services/Interfaces/IBookingService.cs`**

```csharp
using CarRentalSystem.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IBookingService
    {
        Task<BookingDTO> CreateBookingAsync(CreateBookingDTO dto);
        Task<BookingDTO?> GetBookingByIdAsync(int bookingId);
        Task<BookingDTO?> GetBookingByCodeAsync(string bookingCode);
        Task<IEnumerable<BookingDTO>> GetUserBookingsAsync(int userId);
        Task<IEnumerable<BookingDTO>> GetAllBookingsAsync();
        Task<bool> ConfirmBookingAsync(int bookingId);
        Task<bool> CancelBookingAsync(int bookingId, string reason);
        Task<bool> CompleteBookingAsync(int bookingId);
        Task<decimal> CalculateBookingTotalAsync(int carId, DateTime pickupDate, DateTime returnDate, string? discountCode = null);
    }
}
```

### 5.3 Implement Services

**File: `src/CarRentalSystem.Services/Implementations/CarService.cs`**

```csharp
using AutoMapper;
using CarRentalSystem.DataAccess.Entities;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Implementations
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IMapper _mapper;

        public CarService(ICarRepository carRepository, IMapper mapper)
        {
            _carRepository = carRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CarDTO>> GetAllCarsAsync()
        {
            var cars = await _carRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CarDTO>>(cars);
        }

        public async Task<IEnumerable<CarDTO>> GetAvailableCarsAsync(DateTime pickupDate, DateTime returnDate, int? categoryId = null)
        {
            var cars = await _carRepository.GetAvailableCarsAsync(pickupDate, returnDate, categoryId);
            return _mapper.Map<IEnumerable<CarDTO>>(cars);
        }

        public async Task<CarDTO?> GetCarByIdAsync(int carId)
        {
            var car = await _carRepository.GetCarWithDetailsAsync(carId);
            return car != null ? _mapper.Map<CarDTO>(car) : null;
        }

        public async Task<CarDTO> CreateCarAsync(CreateCarDTO dto)
        {
            var car = _mapper.Map<Car>(dto);
            car.Status = "Available";
            car.IsActive = true;
            car.CreatedAt = DateTime.Now;
            car.UpdatedAt = DateTime.Now;

            if (dto.Features != null && dto.Features.Count > 0)
            {
                car.Features = JsonSerializer.Serialize(dto.Features);
            }

            var createdCar = await _carRepository.AddAsync(car);
            return _mapper.Map<CarDTO>(createdCar);
        }

        public async Task<CarDTO> UpdateCarAsync(UpdateCarDTO dto)
        {
            var car = await _carRepository.GetByIdAsync(dto.CarId);
            if (car == null)
                throw new KeyNotFoundException($"Car with ID {dto.CarId} not found");

            _mapper.Map(dto, car);
            car.UpdatedAt = DateTime.Now;

            if (dto.Features != null && dto.Features.Count > 0)
            {
                car.Features = JsonSerializer.Serialize(dto.Features);
            }

            var updatedCar = await _carRepository.UpdateAsync(car);
            return _mapper.Map<CarDTO>(updatedCar);
        }

        public async Task<bool> DeleteCarAsync(int carId)
        {
            return await _carRepository.DeleteAsync(carId);
        }

        public async Task<IEnumerable<CarDTO>> SearchCarsAsync(string searchTerm)
        {
            var cars = await _carRepository.SearchCarsAsync(searchTerm);
            return _mapper.Map<IEnumerable<CarDTO>>(cars);
        }

        public async Task<IEnumerable<CarDTO>> GetCarsByCategoryAsync(int categoryId)
        {
            var cars = await _carRepository.GetCarsByCategoryAsync(categoryId);
            return _mapper.Map<IEnumerable<CarDTO>>(cars);
        }
    }
}
```

### 5.4 AutoMapper Configuration

**File: `src/CarRentalSystem.Services/Mappings/MappingProfile.cs`**

```csharp
using AutoMapper;
using CarRentalSystem.DataAccess.Entities;
using CarRentalSystem.Services.DTOs;
using System.Linq;
using System.Text.Json;

namespace CarRentalSystem.Services.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Car mappings
            CreateMap<Car, CarDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category!.CategoryName))
                .ForMember(dest => dest.Features, opt => opt.MapFrom(src => 
                    string.IsNullOrEmpty(src.Features) ? null : JsonSerializer.Deserialize<List<string>>(src.Features)))
                .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => 
                    src.CarImages.Select(i => i.ImageUrl).ToList()))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 
                    src.Reviews.Any() ? src.Reviews.Average(r => r.Rating) : (double?)null))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.Reviews.Count));

            CreateMap<CreateCarDTO, Car>();
            CreateMap<UpdateCarDTO, Car>();

            // Booking mappings
            CreateMap<Booking, BookingDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User!.FullName))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User!.Email))
                .ForMember(dest => dest.CarBrand, opt => opt.MapFrom(src => src.Car!.Brand))
                .ForMember(dest => dest.CarModel, opt => opt.MapFrom(src => src.Car!.Model))
                .ForMember(dest => dest.CarImageUrl, opt => opt.MapFrom(src => src.Car!.MainImageUrl ?? ""));

            CreateMap<CreateBookingDTO, Booking>();

            // User mappings
            CreateMap<User, UserDTO>();
            CreateMap<CreateUserDTO, User>();
        }
    }
}
```

---

*Tài liệu tiếp tục ở phần 6-8...*

**Lưu ý:** Đây là phần 1 của Implementation Guide (5 sections đầu). Các phần tiếp theo bao gồm:
- Section 6: Implement Presentation Layer (Razor Pages)
- Section 7: Implement SignalR
- Section 8: Testing & Debugging

Bạn muốn tôi tiếp tục với các phần còn lại không?
