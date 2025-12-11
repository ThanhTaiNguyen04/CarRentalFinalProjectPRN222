using CarRentalSystem.Services.DTOs;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentDto?> GetPaymentByIdAsync(int paymentId);
        Task<PaymentDto?> GetPaymentByBookingIdAsync(int bookingId);
        Task<PaymentDto> ProcessPaymentAsync(ProcessPaymentDto processPaymentDto);
        Task<bool> UpdatePaymentStatusAsync(int paymentId, string status);
        Task<bool> RefundPaymentAsync(int paymentId);
    }
}
