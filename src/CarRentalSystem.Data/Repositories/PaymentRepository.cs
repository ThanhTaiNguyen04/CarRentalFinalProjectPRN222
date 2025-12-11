using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<Payment?> GetPaymentByBookingIdAsync(int bookingId)
        {
            return await _dbSet
                .Include(p => p.Booking)
                    .ThenInclude(b => b.User)
                .Include(p => p.Booking.Car)
                .FirstOrDefaultAsync(p => p.BookingId == bookingId);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status)
        {
            return await _dbSet
                .Include(p => p.Booking)
                    .ThenInclude(b => b.User)
                .Where(p => p.PaymentStatus == status)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(string method)
        {
            return await _dbSet
                .Include(p => p.Booking)
                .Where(p => p.PaymentMethod == method)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPaymentsAsync()
        {
            return await _dbSet
                .Where(p => p.PaymentStatus == "Completed")
                .SumAsync(p => p.Amount);
        }
    }
}
