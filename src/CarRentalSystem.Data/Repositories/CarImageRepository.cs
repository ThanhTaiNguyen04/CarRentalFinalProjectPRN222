using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class CarImageRepository : Repository<CarImage>, ICarImageRepository
    {
        public CarImageRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CarImage>> GetImagesByCarIdAsync(int carId)
        {
            return await _dbSet
                .Where(ci => ci.CarId == carId)
                .OrderByDescending(ci => ci.IsPrimary)
                .ThenBy(ci => ci.DisplayOrder)
                .ToListAsync();
        }

        public async Task<CarImage?> GetPrimaryImageAsync(int carId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(ci => ci.CarId == carId && ci.IsPrimary);
        }

        public async Task DeleteImagesByCarIdAsync(int carId)
        {
            var images = await _dbSet.Where(ci => ci.CarId == carId).ToListAsync();
            _dbSet.RemoveRange(images);
        }
    }
}
