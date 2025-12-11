using CarRentalSystem.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingDto>> GetAllBookingsAsync();
        Task<IEnumerable<BookingDto>> GetBookingsByUserIdAsync(int userId);
        Task<IEnumerable<BookingDto>> GetActiveBookingsAsync();
        Task<IEnumerable<BookingDto>> GetPendingBookingsAsync();
        Task<BookingDto?> GetBookingByIdAsync(int bookingId);
        Task<BookingDto?> GetBookingByCodeAsync(string bookingCode);
        Task<BookingCalculationDto> CalculateBookingCostAsync(int carId, DateTime pickupDate, DateTime returnDate, string? discountCode = null);
        Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto);
        Task<bool> UpdateBookingStatusAsync(int bookingId, string status);
        Task<bool> CancelBookingAsync(int bookingId);
        Task<bool> ConfirmBookingAsync(int bookingId);
        Task<bool> CompleteBookingAsync(int bookingId);
    }
}
