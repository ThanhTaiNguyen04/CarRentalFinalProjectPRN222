using CarRentalSystem.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface ICarRepository : IRepository<Car>
    {
        Task<IEnumerable<Car>> GetAvailableCarsAsync();
        Task<IEnumerable<Car>> GetCarsByCategoryAsync(int categoryId);
        Task<IEnumerable<Car>> SearchCarsAsync(string? brand, string? model, int? year, decimal? maxDailyRate);
        Task<Car?> GetCarWithDetailsAsync(int carId);
        Task<IEnumerable<Car>> GetCarsForMaintenanceAsync();
        Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate);
        Task<decimal> GetAverageRatingAsync(int carId);
    }
}
