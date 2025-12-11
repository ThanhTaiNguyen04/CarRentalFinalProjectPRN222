using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly IConfiguration _configuration;
        private readonly decimal _taxRate;

        public BookingService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            INotificationService notificationService,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _notificationService = notificationService;
            _configuration = configuration;
            _taxRate = decimal.Parse(_configuration["PaymentSettings:TaxRate"] ?? "0.1");
        }

        public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _unitOfWork.Bookings.Query()
                .Include(b => b.User)
                .Include(b => b.Car)
                .Include(b => b.Payment)
                .Include(b => b.DiscountCode)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingDto>>(bookings);
        }

        public async Task<IEnumerable<BookingDto>> GetBookingsByUserIdAsync(int userId)
        {
            var bookings = await _unitOfWork.Bookings.GetBookingsByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<BookingDto>>(bookings);
        }

        public async Task<IEnumerable<BookingDto>> GetActiveBookingsAsync()
        {
            var bookings = await _unitOfWork.Bookings.GetActiveBookingsAsync();
            return _mapper.Map<IEnumerable<BookingDto>>(bookings);
        }

        public async Task<IEnumerable<BookingDto>> GetPendingBookingsAsync()
        {
            var bookings = await _unitOfWork.Bookings.GetPendingBookingsAsync();
            return _mapper.Map<IEnumerable<BookingDto>>(bookings);
        }

        public async Task<BookingDto?> GetBookingByIdAsync(int bookingId)
        {
            var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(bookingId);
            return booking != null ? _mapper.Map<BookingDto>(booking) : null;
        }

        public async Task<BookingDto?> GetBookingByCodeAsync(string bookingCode)
        {
            var booking = await _unitOfWork.Bookings.GetBookingByCodeAsync(bookingCode);
            return booking != null ? _mapper.Map<BookingDto>(booking) : null;
        }

        public async Task<BookingCalculationDto> CalculateBookingCostAsync(
            int carId,
            DateTime pickupDate,
            DateTime returnDate,
            string? discountCode = null)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(carId);
            if (car == null)
                throw new Exception("Car not found");

            var rentalDays = (returnDate - pickupDate).Days;
            if (rentalDays <= 0)
                throw new Exception("Return date must be after pickup date");

            var subtotal = car.DailyRate * rentalDays;
            var taxAmount = subtotal * _taxRate;
            decimal discountAmount = 0;
            string? discountCodeApplied = null;

            // Apply discount if provided
            if (!string.IsNullOrEmpty(discountCode))
            {
                var discount = await _unitOfWork.DiscountCodes.GetByCodeAsync(discountCode);
                if (discount != null && await _unitOfWork.DiscountCodes.IsValidDiscountCodeAsync(discountCode, subtotal))
                {
                    if (discount.DiscountType == "Percentage")
                    {
                        discountAmount = subtotal * (discount.DiscountValue / 100);
                        if (discount.MaxDiscountAmount.HasValue && discountAmount > discount.MaxDiscountAmount.Value)
                        {
                            discountAmount = discount.MaxDiscountAmount.Value;
                        }
                    }
                    else // FixedAmount
                    {
                        discountAmount = discount.DiscountValue;
                    }
                    discountCodeApplied = discountCode;
                }
            }

            var totalCost = subtotal + taxAmount - discountAmount;

            return new BookingCalculationDto
            {
                RentalDays = rentalDays,
                DailyRate = car.DailyRate,
                Subtotal = subtotal,
                TaxAmount = taxAmount,
                DiscountAmount = discountAmount,
                TotalCost = totalCost,
                DiscountCodeApplied = discountCodeApplied
            };
        }

        public async Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto)
        {
            // Validate car availability
            if (!await _unitOfWork.Cars.IsCarAvailableAsync(
                createBookingDto.CarId,
                createBookingDto.PickupDate,
                createBookingDto.ReturnDate))
            {
                throw new Exception("Car is not available for the selected dates");
            }

            // Calculate booking cost
            var calculation = await CalculateBookingCostAsync(
                createBookingDto.CarId,
                createBookingDto.PickupDate,
                createBookingDto.ReturnDate,
                createBookingDto.DiscountCode);

            // Create booking
            var booking = _mapper.Map<Booking>(createBookingDto);
            booking.BookingCode = await _unitOfWork.Bookings.GenerateBookingCodeAsync();
            booking.TotalCost = calculation.TotalCost;
            booking.Status = "Pending";

            // Link discount code if applied
            if (!string.IsNullOrEmpty(calculation.DiscountCodeApplied))
            {
                var discount = await _unitOfWork.DiscountCodes.GetByCodeAsync(calculation.DiscountCodeApplied);
                if (discount != null)
                {
                    booking.DiscountCodeId = discount.DiscountCodeId;
                }
            }

            await _unitOfWork.Bookings.AddAsync(booking);
            await _unitOfWork.SaveChangesAsync();

            // Send notification
            await _notificationService.SendNotificationAsync(
                booking.UserId,
                "Booking Created",
                $"Your booking {booking.BookingCode} has been created successfully.",
                "Success");

            return _mapper.Map<BookingDto>(booking);
        }

        public async Task<bool> UpdateBookingStatusAsync(int bookingId, string status)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
            if (booking == null)
                return false;

            booking.Status = status;
            booking.UpdatedAt = DateTime.Now;
            _unitOfWork.Bookings.Update(booking);
            await _unitOfWork.SaveChangesAsync();

            // Send notification
            await _notificationService.SendNotificationAsync(
                booking.UserId,
                "Booking Status Updated",
                $"Your booking {booking.BookingCode} status has been updated to {status}.",
                "Info");

            return true;
        }

        public async Task<bool> CancelBookingAsync(int bookingId)
        {
            return await UpdateBookingStatusAsync(bookingId, "Cancelled");
        }

        public async Task<bool> ConfirmBookingAsync(int bookingId)
        {
            var result = await UpdateBookingStatusAsync(bookingId, "Confirmed");
            
            if (result)
            {
                // Update car status if needed
                var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
                if (booking != null)
                {
                    var car = await _unitOfWork.Cars.GetByIdAsync(booking.CarId);
                    if (car != null && car.Status == "Available")
                    {
                        car.Status = "Rented";
                        _unitOfWork.Cars.Update(car);
                        await _unitOfWork.SaveChangesAsync();
                    }
                }
            }

            return result;
        }

        public async Task<bool> CompleteBookingAsync(int bookingId)
        {
            var result = await UpdateBookingStatusAsync(bookingId, "Completed");
            
            if (result)
            {
                // Update car status back to available
                var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
                if (booking != null)
                {
                    var car = await _unitOfWork.Cars.GetByIdAsync(booking.CarId);
                    if (car != null)
                    {
                        car.Status = "Available";
                        _unitOfWork.Cars.Update(car);
                        await _unitOfWork.SaveChangesAsync();
                    }

                    // Increment discount code usage if applicable
                    if (booking.DiscountCodeId.HasValue)
                    {
                        await _unitOfWork.DiscountCodes.IncrementUsageCountAsync(booking.DiscountCodeId.Value);
                        await _unitOfWork.SaveChangesAsync();
                    }
                }
            }

            return result;
        }
    }
}
