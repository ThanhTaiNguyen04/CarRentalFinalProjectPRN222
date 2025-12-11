using CarRentalSystem.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface IDiscountCodeRepository : IRepository<DiscountCode>
    {
        Task<DiscountCode?> GetByCodeAsync(string code);
        Task<IEnumerable<DiscountCode>> GetActiveDiscountCodesAsync();
        Task<bool> IsValidDiscountCodeAsync(string code, decimal orderAmount);
        Task IncrementUsageCountAsync(int discountCodeId);
        Task<IEnumerable<DiscountCode>> GetExpiringCodesAsync(int daysUntilExpiry = 7);
    }
}
