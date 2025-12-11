using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class MaintenanceRecordRepository : Repository<MaintenanceRecord>, IMaintenanceRecordRepository
    {
        public MaintenanceRecordRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MaintenanceRecord>> GetRecordsByCarIdAsync(int carId)
        {
            return await _dbSet
                .Include(m => m.Car)
                .Where(m => m.CarId == carId)
                .OrderByDescending(m => m.MaintenanceDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRecord>> GetUpcomingMaintenanceAsync()
        {
            var today = DateTime.Now.Date;
            var nextMonth = today.AddMonths(1);

            return await _dbSet
                .Include(m => m.Car)
                .Where(m => m.NextMaintenanceDate.HasValue &&
                           m.NextMaintenanceDate.Value >= today &&
                           m.NextMaintenanceDate.Value <= nextMonth)
                .OrderBy(m => m.NextMaintenanceDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRecord>> GetMaintenanceByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Include(m => m.Car)
                .Where(m => m.MaintenanceDate >= startDate && m.MaintenanceDate <= endDate)
                .OrderBy(m => m.MaintenanceDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalMaintenanceCostAsync(int carId)
        {
            return await _dbSet
                .Where(m => m.CarId == carId)
                .SumAsync(m => m.Cost);
        }
    }
}
