using CarRentalSystem.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface IMaintenanceRecordRepository : IRepository<MaintenanceRecord>
    {
        Task<IEnumerable<MaintenanceRecord>> GetRecordsByCarIdAsync(int carId);
        Task<IEnumerable<MaintenanceRecord>> GetUpcomingMaintenanceAsync();
        Task<IEnumerable<MaintenanceRecord>> GetMaintenanceByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalMaintenanceCostAsync(int carId);
    }
}
