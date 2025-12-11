using CarRentalSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<Payment?> GetPaymentByBookingIdAsync(int bookingId);
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status);
        Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(string method);
        Task<decimal> GetTotalPaymentsAsync();
    }
}
