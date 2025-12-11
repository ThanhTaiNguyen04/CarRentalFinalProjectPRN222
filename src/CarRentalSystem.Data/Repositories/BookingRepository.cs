using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(b => b.Car)
                    .ThenInclude(c => c.CarImages)
                .Include(b => b.Payment)
                .Include(b => b.DiscountCode)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByCarIdAsync(int carId)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Payment)
                .Where(b => b.CarId == carId)
                .OrderByDescending(b => b.PickupDate)
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(int bookingId)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                    .ThenInclude(c => c.CarImages)
                .Include(b => b.Car.Category)
                .Include(b => b.Payment)
                .Include(b => b.DiscountCode)
                .Include(b => b.Reviews)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async Task<Booking?> GetBookingByCodeAsync(string bookingCode)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);
        }

        public async Task<IEnumerable<Booking>> GetActiveBookingsAsync()
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                .Where(b => b.Status == "Active" || b.Status == "Confirmed")
                .OrderBy(b => b.PickupDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetPendingBookingsAsync()
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                .Where(b => b.Status == "Pending")
                .OrderBy(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Car)
                .Include(b => b.Payment)
                .Where(b => b.PickupDate >= startDate && b.ReturnDate <= endDate)
                .OrderBy(b => b.PickupDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _dbSet
                .Where(b => b.Status == "Completed" || b.Status == "Confirmed");

            if (startDate.HasValue)
                query = query.Where(b => b.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(b => b.CreatedAt <= endDate.Value);

            var bookings = await query.ToListAsync();
            return bookings.Sum(b => b.TotalCost);
        }

        public async Task<string> GenerateBookingCodeAsync()
        {
            string code;
            bool exists;

            do
            {
                // Format: BK-YYYYMMDD-XXXX
                code = $"BK-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
                exists = await _dbSet.AnyAsync(b => b.BookingCode == code);
            } while (exists);

            return code;
        }
    }
}
