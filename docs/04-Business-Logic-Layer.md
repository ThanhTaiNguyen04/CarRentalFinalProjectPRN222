# 4️⃣ BUSINESS LOGIC LAYER IMPLEMENTATION

## 📋 Mục Lục
- [Overview](#overview)
- [DTOs (Data Transfer Objects)](#dtos-data-transfer-objects)
- [Service Interfaces](#service-interfaces)
- [Service Implementations](#service-implementations)
- [AutoMapper Configuration](#automapper-configuration)
- [Validation](#validation)
- [Dependency Injection](#dependency-injection)

---

## 🎯 OVERVIEW

### Layer Responsibilities
✅ Business rules và logic  
✅ Data transformation (Entity ↔ DTO)  
✅ Validation  
✅ Transaction management  
✅ Integration với external services  

### Design Patterns
- **Service Layer Pattern**
- **DTO Pattern**
- **Dependency Injection**
- **AutoMapper** cho object mapping

---

## 📦 DTOs (DATA TRANSFER OBJECTS)

### User DTOs

**File:** `src/CarRentalSystem.Services/DTOs/UserDTO.cs`

```csharp
namespace CarRentalSystem.Services.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? DriverLicenseNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? Avatar { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateUserDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? DriverLicenseNumber { get; set; }
    }

    public class UpdateUserDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? DriverLicenseNumber { get; set; }
        public string? Avatar { get; set; }
    }

    public class LoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    public class ChangePasswordDTO
    {
        public int UserId { get; set; }
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
```

### Car DTOs

**File:** `src/CarRentalSystem.Services/DTOs/CarDTO.cs`

```csharp
using System.Collections.Generic;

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
        public bool IsActive { get; set; }
    }

    public class CarListDTO
    {
        public int CarId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? TransmissionType { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? MainImageUrl { get; set; }
        public double? AverageRating { get; set; }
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

    public class CarSearchDTO
    {
        public DateTime? PickupDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int? CategoryId { get; set; }
        public string? SearchTerm { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? TransmissionType { get; set; }
        public int? MinSeatingCapacity { get; set; }
    }
}
```

### Booking DTOs

**File:** `src/CarRentalSystem.Services/DTOs/BookingDTO.cs`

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
        public string? UserPhone { get; set; }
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
        public PaymentDTO? Payment { get; set; }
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

    public class BookingCalculationDTO
    {
        public int TotalDays { get; set; }
        public decimal DailyRate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? DiscountCodeApplied { get; set; }
    }
}
```

### Payment DTOs

**File:** `src/CarRentalSystem.Services/DTOs/PaymentDTO.cs`

```csharp
using System;

namespace CarRentalSystem.Services.DTOs
{
    public class PaymentDTO
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public string PaymentCode { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePaymentDTO
    {
        public int BookingId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Notes { get; set; }
    }

    public class ProcessPaymentDTO
    {
        public int PaymentId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public bool IsSuccessful { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
```

### Dashboard DTOs

**File:** `src/CarRentalSystem.Services/DTOs/DashboardDTO.cs`

```csharp
using System;
using System.Collections.Generic;

namespace CarRentalSystem.Services.DTOs
{
    public class DashboardStatisticsDTO
    {
        public decimal TotalRevenue { get; set; }
        public int TotalBookings { get; set; }
        public decimal AverageBookingValue { get; set; }
        public int CompletedBookings { get; set; }
        public int CancelledBookings { get; set; }
        public int ActiveBookings { get; set; }
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int RentedCars { get; set; }
        public Dictionary<string, int> BookingsByStatus { get; set; } = new();
        public Dictionary<string, int> CarStatusDistribution { get; set; } = new();
        public List<TopCarDTO> TopRentedCars { get; set; } = new();
        public List<RevenueByMonthDTO> RevenueByMonth { get; set; } = new();
    }

    public class TopCarDTO
    {
        public int CarId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int RentalCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public double? AverageRating { get; set; }
    }

    public class RevenueByMonthDTO
    {
        public string Month { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
```

---

## 🔧 SERVICE INTERFACES

### IAuthService

**File:** `src/CarRentalSystem.Services/Interfaces/IAuthService.cs`

```csharp
using CarRentalSystem.Services.DTOs;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserDTO?> LoginAsync(LoginDTO loginDto);
        Task<UserDTO> RegisterAsync(CreateUserDTO createUserDto);
        Task<bool> ChangePasswordAsync(ChangePasswordDTO changePasswordDto);
        Task<bool> EmailExistsAsync(string email);
        Task<UserDTO?> GetUserByIdAsync(int userId);
        Task<UserDTO?> GetUserByEmailAsync(string email);
    }
}
```

### ICarService

**File:** `src/CarRentalSystem.Services/Interfaces/ICarService.cs`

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
        Task<IEnumerable<CarListDTO>> GetCarsForListingAsync();
        Task<IEnumerable<CarDTO>> GetAvailableCarsAsync(DateTime pickupDate, DateTime returnDate, int? categoryId = null);
        Task<CarDTO?> GetCarByIdAsync(int carId);
        Task<CarDTO> CreateCarAsync(CreateCarDTO dto);
        Task<CarDTO> UpdateCarAsync(UpdateCarDTO dto);
        Task<bool> DeleteCarAsync(int carId);
        Task<IEnumerable<CarDTO>> SearchCarsAsync(CarSearchDTO searchDto);
        Task<IEnumerable<CarDTO>> GetCarsByCategoryAsync(int categoryId);
        Task<IEnumerable<CarDTO>> GetTopRentedCarsAsync(int count = 5);
        Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate);
    }
}
```

### IBookingService

**File:** `src/CarRentalSystem.Services/Interfaces/IBookingService.cs`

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
        Task<IEnumerable<BookingDTO>> GetBookingsByStatusAsync(string status);
        Task<bool> ConfirmBookingAsync(int bookingId);
        Task<bool> CancelBookingAsync(int bookingId, string reason);
        Task<bool> CompleteBookingAsync(int bookingId);
        Task<bool> StartBookingAsync(int bookingId);
        Task<BookingCalculationDTO> CalculateBookingCostAsync(int carId, DateTime pickupDate, DateTime returnDate, string? discountCode = null);
    }
}
```

### IPaymentService

**File:** `src/CarRentalSystem.Services/Interfaces/IPaymentService.cs`

```csharp
using CarRentalSystem.Services.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentDTO> CreatePaymentAsync(CreatePaymentDTO dto);
        Task<PaymentDTO?> GetPaymentByIdAsync(int paymentId);
        Task<PaymentDTO?> GetPaymentByBookingIdAsync(int bookingId);
        Task<bool> ProcessPaymentAsync(ProcessPaymentDTO dto);
        Task<bool> RefundPaymentAsync(int paymentId, string reason);
        Task<IEnumerable<PaymentDTO>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
```

### IDashboardService

**File:** `src/CarRentalSystem.Services/Interfaces/IDashboardService.cs`

```csharp
using CarRentalSystem.Services.DTOs;
using System;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStatisticsDTO> GetDashboardStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
        Task<int> GetTotalBookingsAsync(DateTime startDate, DateTime endDate);
    }
}
```

---

## 💼 SERVICE IMPLEMENTATIONS

### AuthService

**File:** `src/CarRentalSystem.Services/Implementations/AuthService.cs`

```csharp
using AutoMapper;
using CarRentalSystem.DataAccess.Entities;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IMapper _mapper;

        public AuthService(IRepository<User> userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserDTO?> LoginAsync(LoginDTO loginDto)
        {
            var user = await _userRepository.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            
            if (user == null || !user.IsActive)
                return null;

            // Verify password using BCrypt
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                return null;

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> RegisterAsync(CreateUserDTO createUserDto)
        {
            // Check if email already exists
            if (await EmailExistsAsync(createUserDto.Email))
                throw new InvalidOperationException("Email already registered");

            var user = _mapper.Map<User>(createUserDto);
            
            // Hash password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password);
            user.Role = "Customer";
            user.IsActive = true;
            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;

            var createdUser = await _userRepository.AddAsync(user);
            return _mapper.Map<UserDTO>(createdUser);
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDTO changePasswordDto)
        {
            var user = await _userRepository.GetByIdAsync(changePasswordDto.UserId);
            
            if (user == null)
                return false;

            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
                return false;

            // Update password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
            user.UpdatedAt = DateTime.Now;

            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userRepository.ExistsAsync(u => u.Email == email);
        }

        public async Task<UserDTO?> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return user != null ? _mapper.Map<UserDTO>(user) : null;
        }

        public async Task<UserDTO?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.FirstOrDefaultAsync(u => u.Email == email);
            return user != null ? _mapper.Map<UserDTO>(user) : null;
        }
    }
}
```

### CarService

**File:** `src/CarRentalSystem.Services/Implementations/CarService.cs`

```csharp
using AutoMapper;
using CarRentalSystem.DataAccess.Entities;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public async Task<IEnumerable<CarListDTO>> GetCarsForListingAsync()
        {
            var cars = await _carRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CarListDTO>>(cars.Where(c => c.IsActive));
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

        public async Task<IEnumerable<CarDTO>> SearchCarsAsync(CarSearchDTO searchDto)
        {
            IEnumerable<Car> cars;

            if (searchDto.PickupDate.HasValue && searchDto.ReturnDate.HasValue)
            {
                cars = await _carRepository.GetAvailableCarsAsync(
                    searchDto.PickupDate.Value, 
                    searchDto.ReturnDate.Value, 
                    searchDto.CategoryId);
            }
            else if (!string.IsNullOrEmpty(searchDto.SearchTerm))
            {
                cars = await _carRepository.SearchCarsAsync(searchDto.SearchTerm);
            }
            else
            {
                cars = await _carRepository.GetAllAsync();
            }

            // Apply additional filters
            var filteredCars = cars.AsQueryable();

            if (searchDto.MinPrice.HasValue)
                filteredCars = filteredCars.Where(c => c.DailyRate >= searchDto.MinPrice.Value);

            if (searchDto.MaxPrice.HasValue)
                filteredCars = filteredCars.Where(c => c.DailyRate <= searchDto.MaxPrice.Value);

            if (!string.IsNullOrEmpty(searchDto.TransmissionType))
                filteredCars = filteredCars.Where(c => c.TransmissionType == searchDto.TransmissionType);

            if (searchDto.MinSeatingCapacity.HasValue)
                filteredCars = filteredCars.Where(c => c.SeatingCapacity >= searchDto.MinSeatingCapacity.Value);

            return _mapper.Map<IEnumerable<CarDTO>>(filteredCars);
        }

        public async Task<IEnumerable<CarDTO>> GetCarsByCategoryAsync(int categoryId)
        {
            var cars = await _carRepository.GetCarsByCategoryAsync(categoryId);
            return _mapper.Map<IEnumerable<CarDTO>>(cars);
        }

        public async Task<IEnumerable<CarDTO>> GetTopRentedCarsAsync(int count = 5)
        {
            var cars = await _carRepository.GetTopRentedCarsAsync(count);
            return _mapper.Map<IEnumerable<CarDTO>>(cars);
        }

        public async Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate)
        {
            return await _carRepository.IsCarAvailableAsync(carId, pickupDate, returnDate);
        }
    }
}
```

### BookingService

**File:** `src/CarRentalSystem.Services/Implementations/BookingService.cs`

```csharp
using AutoMapper;
using CarRentalSystem.DataAccess.Entities;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ICarRepository _carRepository;
        private readonly IRepository<DiscountCode> _discountRepository;
        private readonly IMapper _mapper;
        private const decimal TAX_RATE = 0.10m; // 10% VAT

        public BookingService(
            IBookingRepository bookingRepository,
            ICarRepository carRepository,
            IRepository<DiscountCode> discountRepository,
            IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _carRepository = carRepository;
            _discountRepository = discountRepository;
            _mapper = mapper;
        }

        public async Task<BookingDTO> CreateBookingAsync(CreateBookingDTO dto)
        {
            // Validate car availability
            if (!await _carRepository.IsCarAvailableAsync(dto.CarId, dto.PickupDate, dto.ReturnDate))
                throw new InvalidOperationException("Car is not available for selected dates");

            var car = await _carRepository.GetByIdAsync(dto.CarId);
            if (car == null)
                throw new KeyNotFoundException("Car not found");

            // Calculate costs
            var calculation = await CalculateBookingCostAsync(
                dto.CarId, dto.PickupDate, dto.ReturnDate, dto.DiscountCode);

            // Create booking
            var booking = new Booking
            {
                UserId = dto.UserId,
                CarId = dto.CarId,
                BookingCode = GenerateBookingCode(),
                PickupDate = dto.PickupDate,
                ReturnDate = dto.ReturnDate,
                PickupLocation = dto.PickupLocation,
                ReturnLocation = dto.ReturnLocation,
                TotalDays = calculation.TotalDays,
                DailyRate = calculation.DailyRate,
                SubTotal = calculation.SubTotal,
                DiscountAmount = calculation.DiscountAmount,
                TaxAmount = calculation.TaxAmount,
                TotalAmount = calculation.TotalAmount,
                Status = "Pending",
                Notes = dto.Notes,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            var createdBooking = await _bookingRepository.AddAsync(booking);
            
            // Update car status to Reserved
            car.Status = "Reserved";
            await _carRepository.UpdateAsync(car);

            return _mapper.Map<BookingDTO>(createdBooking);
        }

        public async Task<BookingCalculationDTO> CalculateBookingCostAsync(
            int carId, DateTime pickupDate, DateTime returnDate, string? discountCode = null)
        {
            var car = await _carRepository.GetByIdAsync(carId);
            if (car == null)
                throw new KeyNotFoundException("Car not found");

            var totalDays = (int)(returnDate - pickupDate).TotalDays;
            if (totalDays < 1)
                throw new InvalidOperationException("Booking must be at least 1 day");

            var dailyRate = car.DailyRate;
            var subTotal = totalDays * dailyRate;
            var discountAmount = 0m;

            // Apply discount code if provided
            if (!string.IsNullOrEmpty(discountCode))
            {
                var discount = await _discountRepository.FirstOrDefaultAsync(
                    d => d.Code == discountCode && 
                         d.IsActive && 
                         DateTime.Now >= d.ValidFrom && 
                         DateTime.Now <= d.ValidTo);

                if (discount != null && subTotal >= discount.MinBookingAmount)
                {
                    if (discount.DiscountType == "Percentage")
                    {
                        discountAmount = subTotal * (discount.DiscountValue / 100);
                        if (discount.MaxDiscountAmount.HasValue)
                            discountAmount = Math.Min(discountAmount, discount.MaxDiscountAmount.Value);
                    }
                    else if (discount.DiscountType == "FixedAmount")
                    {
                        discountAmount = discount.DiscountValue;
                    }
                }
            }

            var taxableAmount = subTotal - discountAmount;
            var taxAmount = taxableAmount * TAX_RATE;
            var totalAmount = taxableAmount + taxAmount;

            return new BookingCalculationDTO
            {
                TotalDays = totalDays,
                DailyRate = dailyRate,
                SubTotal = subTotal,
                DiscountAmount = discountAmount,
                TaxAmount = taxAmount,
                TotalAmount = totalAmount,
                DiscountCodeApplied = !string.IsNullOrEmpty(discountCode) && discountAmount > 0 ? discountCode : null
            };
        }

        public async Task<BookingDTO?> GetBookingByIdAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            return booking != null ? _mapper.Map<BookingDTO>(booking) : null;
        }

        public async Task<BookingDTO?> GetBookingByCodeAsync(string bookingCode)
        {
            var booking = await _bookingRepository.GetBookingByCodeAsync(bookingCode);
            return booking != null ? _mapper.Map<BookingDTO>(booking) : null;
        }

        public async Task<IEnumerable<BookingDTO>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }

        public async Task<IEnumerable<BookingDTO>> GetAllBookingsAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }

        public async Task<IEnumerable<BookingDTO>> GetBookingsByStatusAsync(string status)
        {
            var bookings = await _bookingRepository.GetBookingsByStatusAsync(status);
            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }

        public async Task<bool> ConfirmBookingAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null || booking.Status != "Pending")
                return false;

            booking.Status = "Confirmed";
            booking.UpdatedAt = DateTime.Now;
            await _bookingRepository.UpdateAsync(booking);

            return true;
        }

        public async Task<bool> StartBookingAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null || booking.Status != "Confirmed")
                return false;

            booking.Status = "InProgress";
            booking.UpdatedAt = DateTime.Now;
            await _bookingRepository.UpdateAsync(booking);

            // Update car status
            var car = await _carRepository.GetByIdAsync(booking.CarId);
            if (car != null)
            {
                car.Status = "Rented";
                await _carRepository.UpdateAsync(car);
            }

            return true;
        }

        public async Task<bool> CompleteBookingAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null || booking.Status != "InProgress")
                return false;

            booking.Status = "Completed";
            booking.UpdatedAt = DateTime.Now;
            await _bookingRepository.UpdateAsync(booking);

            // Update car status back to Available
            var car = await _carRepository.GetByIdAsync(booking.CarId);
            if (car != null)
            {
                car.Status = "Available";
                await _carRepository.UpdateAsync(car);
            }

            return true;
        }

        public async Task<bool> CancelBookingAsync(int bookingId, string reason)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                return false;

            booking.Status = "Cancelled";
            booking.Notes = $"Cancelled: {reason}";
            booking.UpdatedAt = DateTime.Now;
            await _bookingRepository.UpdateAsync(booking);

            // Update car status back to Available if it was Reserved
            var car = await _carRepository.GetByIdAsync(booking.CarId);
            if (car != null && car.Status == "Reserved")
            {
                car.Status = "Available";
                await _carRepository.UpdateAsync(car);
            }

            return true;
        }

        private string GenerateBookingCode()
        {
            return $"BK-{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}
```

### DashboardService

**File:** `src/CarRentalSystem.Services/Implementations/DashboardService.cs`

```csharp
using AutoMapper;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ICarRepository _carRepository;
        private readonly IMapper _mapper;

        public DashboardService(
            IBookingRepository bookingRepository,
            ICarRepository carRepository,
            IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _carRepository = carRepository;
            _mapper = mapper;
        }

        public async Task<DashboardStatisticsDTO> GetDashboardStatisticsAsync(
            DateTime? startDate = null, DateTime? endDate = null)
        {
            startDate ??= DateTime.Now.AddMonths(-1);
            endDate ??= DateTime.Now;

            var statistics = new DashboardStatisticsDTO();

            // Get all bookings in date range
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate.Value, endDate.Value);
            var bookingsList = bookings.ToList();

            // Total revenue (excluding cancelled)
            statistics.TotalRevenue = bookingsList
                .Where(b => b.Status != "Cancelled")
                .Sum(b => b.TotalAmount);

            // Booking counts
            statistics.TotalBookings = bookingsList.Count;
            statistics.CompletedBookings = bookingsList.Count(b => b.Status == "Completed");
            statistics.CancelledBookings = bookingsList.Count(b => b.Status == "Cancelled");
            statistics.ActiveBookings = bookingsList.Count(b => b.Status == "InProgress");

            // Average booking value
            statistics.AverageBookingValue = statistics.TotalBookings > 0
                ? statistics.TotalRevenue / statistics.TotalBookings
                : 0;

            // Bookings by status
            statistics.BookingsByStatus = await _bookingRepository
                .GetBookingStatisticsByStatusAsync(startDate.Value, endDate.Value);

            // Car statistics
            var allCars = await _carRepository.GetAllAsync();
            var carsList = allCars.Where(c => c.IsActive).ToList();
            
            statistics.TotalCars = carsList.Count;
            statistics.AvailableCars = carsList.Count(c => c.Status == "Available");
            statistics.RentedCars = carsList.Count(c => c.Status == "Rented");

            // Car status distribution
            statistics.CarStatusDistribution = await _carRepository.GetCarStatusDistributionAsync();

            // Top rented cars
            var topCars = await _carRepository.GetTopRentedCarsAsync(5);
            statistics.TopRentedCars = _mapper.Map<List<TopCarDTO>>(topCars);

            // Revenue by month
            statistics.RevenueByMonth = bookingsList
                .Where(b => b.Status != "Cancelled")
                .GroupBy(b => b.CreatedAt.ToString("yyyy-MM"))
                .Select(g => new RevenueByMonthDTO
                {
                    Month = g.Key,
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.TotalAmount)
                })
                .OrderBy(r => r.Month)
                .ToList();

            return statistics;
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate)
        {
            return await _bookingRepository.GetTotalRevenueAsync(startDate, endDate);
        }

        public async Task<int> GetTotalBookingsAsync(DateTime startDate, DateTime endDate)
        {
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate);
            return bookings.Count();
        }
    }
}
```

---

## 🗺️ AUTOMAPPER CONFIGURATION

**File:** `src/CarRentalSystem.Services/Mappings/MappingProfile.cs`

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
            // User mappings
            CreateMap<User, UserDTO>();
            CreateMap<CreateUserDTO, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // Car mappings
            CreateMap<Car, CarDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category!.CategoryName))
                .ForMember(dest => dest.Features, opt => opt.MapFrom(src => 
                    string.IsNullOrEmpty(src.Features) 
                        ? null 
                        : JsonSerializer.Deserialize<List<string>>(src.Features, (JsonSerializerOptions?)null)))
                .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => 
                    src.CarImages.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).ToList()))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 
                    src.Reviews.Any() ? src.Reviews.Average(r => (double)r.Rating) : (double?)null))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.Reviews.Count));

            CreateMap<Car, CarListDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category!.CategoryName))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 
                    src.Reviews.Any() ? src.Reviews.Average(r => (double)r.Rating) : (double?)null));

            CreateMap<CreateCarDTO, Car>()
                .ForMember(dest => dest.Features, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<UpdateCarDTO, Car>()
                .ForMember(dest => dest.Features, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // Booking mappings
            CreateMap<Booking, BookingDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User!.FullName))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User!.Email))
                .ForMember(dest => dest.UserPhone, opt => opt.MapFrom(src => src.User!.PhoneNumber))
                .ForMember(dest => dest.CarBrand, opt => opt.MapFrom(src => src.Car!.Brand))
                .ForMember(dest => dest.CarModel, opt => opt.MapFrom(src => src.Car!.Model))
                .ForMember(dest => dest.CarImageUrl, opt => opt.MapFrom(src => 
                    src.Car!.MainImageUrl ?? src.Car.CarImages.FirstOrDefault()!.ImageUrl ?? ""));

            CreateMap<CreateBookingDTO, Booking>();

            // Payment mappings
            CreateMap<Payment, PaymentDTO>();
            CreateMap<CreatePaymentDTO, Payment>();

            // Car for TopCarDTO
            CreateMap<Car, TopCarDTO>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.MainImageUrl))
                .ForMember(dest => dest.RentalCount, opt => opt.Ignore())
                .ForMember(dest => dest.TotalRevenue, opt => opt.Ignore())
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 
                    src.Reviews.Any() ? src.Reviews.Average(r => (double)r.Rating) : (double?)null));
        }
    }
}
```

---

## ✅ DEPENDENCY INJECTION SETUP

**File:** `src/CarRentalSystem.Web/Program.cs` (Updated)

```csharp
using CarRentalSystem.DataAccess.Data;
using CarRentalSystem.DataAccess.Repositories.Implementations;
using CarRentalSystem.DataAccess.Repositories.Interfaces;
using CarRentalSystem.Services.Implementations;
using CarRentalSystem.Services.Interfaces;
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

// Register Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(CarRentalSystem.Services.Mappings.MappingProfile));

// Add Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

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

app.UseSession();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
```

---

## 📝 CHECKLIST

- [ ] ✅ All DTOs created (User, Car, Booking, Payment, Dashboard)
- [ ] ✅ All Service Interfaces defined
- [ ] ✅ AuthService implemented
- [ ] ✅ CarService implemented
- [ ] ✅ BookingService implemented với business logic
- [ ] ✅ DashboardService implemented
- [ ] ✅ AutoMapper MappingProfile configured
- [ ] ✅ All services registered in DI container
- [ ] ✅ BCrypt password hashing
- [ ] ✅ Business validation logic
- [ ] ✅ No compilation errors

---

## 🎯 TIẾP THEO

👉 **[05-Presentation-Layer.md](./05-Presentation-Layer.md)** - Implement Razor Pages và UI

---

**Estimated Time:** 3-4 giờ  
**Difficulty:** ⭐⭐⭐ Medium-Hard

💡 **Tip:** Test từng service method sau khi implement để đảm bảo business logic hoạt động đúng!
