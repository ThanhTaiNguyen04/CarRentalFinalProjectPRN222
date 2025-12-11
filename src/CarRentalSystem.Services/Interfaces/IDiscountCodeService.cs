using CarRentalSystem.Services.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IDiscountCodeService
    {
        Task<IEnumerable<DiscountCodeDto>> GetAllDiscountCodesAsync();
        Task<IEnumerable<DiscountCodeDto>> GetActiveDiscountCodesAsync();
        Task<DiscountCodeDto?> GetDiscountCodeByIdAsync(int discountCodeId);
        Task<DiscountCodeDto?> GetDiscountCodeByCodeAsync(string code);
        Task<bool> ValidateDiscountCodeAsync(string code, decimal orderAmount);
        Task<decimal> CalculateDiscountAsync(string code, decimal orderAmount);
        Task<DiscountCodeDto> CreateDiscountCodeAsync(CreateDiscountCodeDto createDiscountCodeDto);
        Task<bool> UpdateDiscountCodeAsync(int discountCodeId, CreateDiscountCodeDto updateDiscountCodeDto);
        Task<bool> DeactivateDiscountCodeAsync(int discountCodeId);
    }
}
