using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class CarCategoryRepository : Repository<CarCategory>, ICarCategoryRepository
    {
        public CarCategoryRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<CarCategory?> GetCategoryWithCarsAsync(int categoryId)
        {
            return await _dbSet
                .Include(c => c.Cars)
                    .ThenInclude(car => car.CarImages)
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        }

        public async Task<IEnumerable<CarCategory>> GetCategoriesWithCarCountAsync()
        {
            return await _dbSet
                .Include(c => c.Cars)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }
    }
}
