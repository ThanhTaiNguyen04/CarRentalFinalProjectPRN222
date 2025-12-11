using CarRentalSystem.Services.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface ICarCategoryService
    {
        Task<IEnumerable<CarCategoryDto>> GetAllCategoriesAsync();
        Task<CarCategoryDto?> GetCategoryByIdAsync(int categoryId);
        Task<CarCategoryDto> CreateCategoryAsync(CreateCarCategoryDto createCategoryDto);
        Task<bool> UpdateCategoryAsync(int categoryId, CreateCarCategoryDto updateCategoryDto);
        Task<bool> DeleteCategoryAsync(int categoryId);
    }
}
