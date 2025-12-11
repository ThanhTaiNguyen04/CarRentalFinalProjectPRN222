using CarRentalSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface ICarImageRepository : IRepository<CarImage>
    {
        Task<IEnumerable<CarImage>> GetImagesByCarIdAsync(int carId);
        Task<CarImage?> GetPrimaryImageAsync(int carId);
        Task DeleteImagesByCarIdAsync(int carId);
    }
}
