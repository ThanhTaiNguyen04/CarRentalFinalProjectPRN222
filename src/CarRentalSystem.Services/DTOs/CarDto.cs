using System;
using System.Collections.Generic;

namespace CarRentalSystem.Services.DTOs
{
    public class CarDto
    {
        public int CarId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Color { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public int SeatingCapacity { get; set; }
        public string TransmissionType { get; set; } = string.Empty;
        public string? FuelType { get; set; }
        public decimal Mileage { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = "Available";
        public List<string> Features { get; set; } = new();
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Location { get; set; }
        public List<CarImageDto> CarImages { get; set; } = new();
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        
        // Owner information
        public int? OwnerId { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerEmail { get; set; }
        public string? OwnerPhone { get; set; }
        public double OwnerRating { get; set; }
        public int OwnerTotalTrips { get; set; }
        
        // Computed properties for views
        public string Name => $"{Brand} {Model}";
        public string ImageUrl => CarImages.Count > 0 ? CarImages[0].ImageUrl : "/images/default-car.jpg";
        public bool IsAvailable => Status == "Available";
        public int TotalReviews => ReviewCount;
        public int TotalBookings { get; set; }
    }

    public class CarListDto
    {
        public int CarId { get; set; }
        public int CategoryId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = "Available";
        public string CategoryName { get; set; } = string.Empty;
        public string? PrimaryImageUrl { get; set; }
        public double AverageRating { get; set; }
        
        // Computed properties for views
        public string Name => $"{Brand} {Model}";
        public string ImageUrl => PrimaryImageUrl ?? "/images/default-car.jpg";
        public bool IsAvailable => Status == "Available";
        public int TotalReviews { get; set; }
        public int TotalBookings { get; set; }
        public string TransmissionType { get; set; } = string.Empty;
        public string? FuelType { get; set; }
        public int SeatingCapacity { get; set; }
    }

    public class CreateCarDto
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Color { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public int SeatingCapacity { get; set; }
        public string TransmissionType { get; set; } = string.Empty;
        public string? FuelType { get; set; }
        public decimal Mileage { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = "Available";
        public List<string> Features { get; set; } = new();
        public int CategoryId { get; set; }
    }

    public class UpdateCarDto
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Color { get; set; }
        public int SeatingCapacity { get; set; }
        public string TransmissionType { get; set; } = string.Empty;
        public string? FuelType { get; set; }
        public decimal Mileage { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = "Available";
        public List<string> Features { get; set; } = new();
        public int CategoryId { get; set; }
    }

    public class CarSearchDto
    {
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public decimal? MaxDailyRate { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
