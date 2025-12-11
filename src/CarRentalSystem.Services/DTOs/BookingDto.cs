using System;

namespace CarRentalSystem.Services.DTOs
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int CarId { get; set; }
        public string CarInfo { get; set; } = string.Empty;
        public string BookingCode { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int RentalDays { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? SpecialRequests { get; set; }
        public string? DiscountCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public PaymentDto? Payment { get; set; }
        
        // Customer Information
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        
    // Pricing Information
    public decimal DailyRate { get; set; }
    
    // Payment Information
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    
    // Additional properties for views
    public string CarName => CarInfo;
    public decimal TotalAmount => TotalCost;
    public string PickupLocation { get; set; } = string.Empty;
    public string ReturnLocation { get; set; } = string.Empty;
    public bool HasReview { get; set; }
}    public class CreateBookingDto
    {
        public int UserId { get; set; }
        public int CarId { get; set; }
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string PickupLocation { get; set; } = string.Empty;
        public string ReturnLocation { get; set; } = string.Empty;
        public string? SpecialRequests { get; set; }
        public string? DiscountCode { get; set; }
        
        // Customer Information
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        
        // Payment Information
        public string PaymentMethod { get; set; } = "Cash";
    }

    public class BookingCalculationDto
    {
        public int RentalDays { get; set; }
        public decimal DailyRate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalCost { get; set; }
        public string? DiscountCodeApplied { get; set; }
    }

    public class UpdateBookingStatusDto
    {
        public int BookingId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
