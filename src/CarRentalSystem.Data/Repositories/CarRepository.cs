using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class CarRepository : Repository<Car>, ICarRepository
    {
        public CarRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Car>> GetAvailableCarsAsync()
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Status == "Available")
                .OrderBy(c => c.DailyRate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetCarsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.CategoryId == categoryId)
                .OrderBy(c => c.DailyRate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> SearchCarsAsync(string? brand, string? model, int? year, decimal? maxDailyRate)
        {
            var query = _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Status == "Available");

            if (!string.IsNullOrEmpty(brand))
                query = query.Where(c => c.Brand.Contains(brand));

            if (!string.IsNullOrEmpty(model))
                query = query.Where(c => c.Model.Contains(model));

            if (year.HasValue)
                query = query.Where(c => c.Year == year.Value);

            if (maxDailyRate.HasValue)
                query = query.Where(c => c.DailyRate <= maxDailyRate.Value);

            return await query.OrderBy(c => c.DailyRate).ToListAsync();
        }

        public async Task<Car?> GetCarWithDetailsAsync(int carId)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Include(c => c.Reviews)
                    .ThenInclude(r => r.User)
                .Include(c => c.MaintenanceRecords)
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.CarId == carId);
        }

        public async Task<IEnumerable<Car>> GetCarsForMaintenanceAsync()
        {
            return await _dbSet
                .Include(c => c.MaintenanceRecords)
                .Where(c => c.Status == "Maintenance")
                .OrderBy(c => c.Brand)
                .ToListAsync();
        }

        public async Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate)
        {
            var car = await _dbSet
                .Include(c => c.Bookings)
                .FirstOrDefaultAsync(c => c.CarId == carId);

            if (car == null || car.Status != "Available")
                return false;

            // Check for overlapping bookings
            var hasOverlap = car.Bookings.Any(b =>
                (b.Status == "Confirmed" || b.Status == "Active") &&
                b.PickupDate < returnDate &&
                b.ReturnDate > pickupDate);

            return !hasOverlap;
        }

        public async Task<decimal> GetAverageRatingAsync(int carId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.CarId == carId)
                .ToListAsync();

            if (!reviews.Any())
                return 0;

            return (decimal)reviews.Average(r => r.Rating);
        }
    }
}
