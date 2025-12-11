using CarRentalSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface ICarCategoryRepository : IRepository<CarCategory>
    {
        Task<CarCategory?> GetCategoryWithCarsAsync(int categoryId);
        Task<IEnumerable<CarCategory>> GetCategoriesWithCarCountAsync();
    }
}
