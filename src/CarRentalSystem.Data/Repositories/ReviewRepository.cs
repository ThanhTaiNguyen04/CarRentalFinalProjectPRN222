using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Review>> GetReviewsByCarIdAsync(int carId)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Booking)
                .Where(r => r.CarId == carId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(r => r.Car)
                .Include(r => r.Booking)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Review?> GetReviewByBookingIdAsync(int bookingId)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Car)
                .FirstOrDefaultAsync(r => r.BookingId == bookingId);
        }

        public async Task<double> GetAverageRatingByCarIdAsync(int carId)
        {
            var reviews = await _dbSet
                .Where(r => r.CarId == carId)
                .ToListAsync();

            if (!reviews.Any())
                return 0;

            return reviews.Average(r => r.Rating);
        }

        public async Task<IEnumerable<Review>> GetTopRatedReviewsAsync(int count = 10)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Car)
                    .ThenInclude(c => c.CarImages)
                .OrderByDescending(r => r.Rating)
                .ThenByDescending(r => r.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
