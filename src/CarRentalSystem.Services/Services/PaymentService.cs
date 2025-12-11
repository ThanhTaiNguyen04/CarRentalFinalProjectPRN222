using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;

        public PaymentService(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _notificationService = notificationService;
        }

        public async Task<PaymentDto?> GetPaymentByIdAsync(int paymentId)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId);
            return payment != null ? _mapper.Map<PaymentDto>(payment) : null;
        }

        public async Task<PaymentDto?> GetPaymentByBookingIdAsync(int bookingId)
        {
            var payment = await _unitOfWork.Payments.GetPaymentByBookingIdAsync(bookingId);
            return payment != null ? _mapper.Map<PaymentDto>(payment) : null;
        }

        public async Task<PaymentDto> ProcessPaymentAsync(ProcessPaymentDto processPaymentDto)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(processPaymentDto.BookingId);
            if (booking == null)
                throw new Exception("Booking not found");

            // Check if payment already exists
            var existingPayment = await _unitOfWork.Payments.GetPaymentByBookingIdAsync(processPaymentDto.BookingId);
            if (existingPayment != null)
                throw new Exception("Payment already exists for this booking");

            // Create payment
            var payment = new Payment
            {
                BookingId = processPaymentDto.BookingId,
                Amount = booking.TotalCost,
                PaymentMethod = processPaymentDto.PaymentMethod,
                PaymentStatus = "Processing",
                TransactionId = processPaymentDto.TransactionId ?? Guid.NewGuid().ToString(),
                PaymentDate = DateTime.Now,
                PaymentNotes = processPaymentDto.PaymentNotes
            };

            await _unitOfWork.Payments.AddAsync(payment);

            // Simulate payment processing (in real app, integrate with payment gateway)
            await Task.Delay(1000);
            payment.PaymentStatus = "Completed";

            await _unitOfWork.SaveChangesAsync();

            // Send notification
            await _notificationService.SendNotificationAsync(
                booking.UserId,
                "Payment Successful",
                $"Payment of {payment.Amount:N0} VND for booking {booking.BookingCode} has been completed.",
                "Success");

            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<bool> UpdatePaymentStatusAsync(int paymentId, string status)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId);
            if (payment == null)
                return false;

            payment.PaymentStatus = status;
            _unitOfWork.Payments.Update(payment);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RefundPaymentAsync(int paymentId)
        {
            var payment = await _unitOfWork.Payments.GetPaymentByBookingIdAsync(paymentId);
            if (payment == null || payment.PaymentStatus != "Completed")
                return false;

            payment.PaymentStatus = "Refunded";
            payment.PaymentNotes += $"\nRefunded on {DateTime.Now:yyyy-MM-dd HH:mm}";
            _unitOfWork.Payments.Update(payment);
            await _unitOfWork.SaveChangesAsync();

            // Send notification
            var booking = await _unitOfWork.Bookings.GetByIdAsync(payment.BookingId);
            if (booking != null)
            {
                await _notificationService.SendNotificationAsync(
                    booking.UserId,
                    "Payment Refunded",
                    $"Payment of {payment.Amount:N0} VND has been refunded for booking {booking.BookingCode}.",
                    "Info");
            }

            return true;
        }
    }
}
