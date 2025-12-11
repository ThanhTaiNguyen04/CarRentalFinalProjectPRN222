using CarRentalSystem.Services.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface ICarService
    {
        Task<IEnumerable<CarListDto>> GetAllCarsAsync();
        Task<IEnumerable<CarListDto>> GetAvailableCarsAsync();
        Task<IEnumerable<CarListDto>> GetCarsByCategoryAsync(int categoryId);
        Task<IEnumerable<CarListDto>> SearchCarsAsync(CarSearchDto searchDto);
        Task<CarDto?> GetCarByIdAsync(int carId);
        Task<CarDto> CreateCarAsync(CreateCarDto createCarDto);
        Task<bool> UpdateCarAsync(int carId, UpdateCarDto updateCarDto);
        Task<bool> DeleteCarAsync(int carId);
        Task<bool> UpdateCarStatusAsync(int carId, string status);
        Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate);
    }
}
