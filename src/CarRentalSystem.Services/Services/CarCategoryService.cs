using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class CarCategoryService : ICarCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CarCategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CarCategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.CarCategories.GetCategoriesWithCarCountAsync();
            return _mapper.Map<IEnumerable<CarCategoryDto>>(categories);
        }

        public async Task<CarCategoryDto?> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _unitOfWork.CarCategories.GetByIdAsync(categoryId);
            return category != null ? _mapper.Map<CarCategoryDto>(category) : null;
        }

        public async Task<CarCategoryDto> CreateCategoryAsync(CreateCarCategoryDto createCategoryDto)
        {
            var category = _mapper.Map<CarCategory>(createCategoryDto);
            await _unitOfWork.CarCategories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CarCategoryDto>(category);
        }

        public async Task<bool> UpdateCategoryAsync(int categoryId, CreateCarCategoryDto updateCategoryDto)
        {
            var category = await _unitOfWork.CarCategories.GetByIdAsync(categoryId);
            if (category == null)
                return false;

            category.CategoryName = updateCategoryDto.CategoryName;
            category.Description = updateCategoryDto.Description;

            _unitOfWork.CarCategories.Update(category);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            var category = await _unitOfWork.CarCategories.GetByIdAsync(categoryId);
            if (category == null)
                return false;

            _unitOfWork.CarCategories.Delete(category);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
