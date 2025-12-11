using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class DiscountCodeRepository : Repository<DiscountCode>, IDiscountCodeRepository
    {
        public DiscountCodeRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<DiscountCode?> GetByCodeAsync(string code)
        {
            return await _dbSet.FirstOrDefaultAsync(dc => dc.Code == code);
        }

        public async Task<IEnumerable<DiscountCode>> GetActiveDiscountCodesAsync()
        {
            var now = DateTime.Now;
            return await _dbSet
                .Where(dc => dc.IsActive &&
                           dc.ValidFrom <= now &&
                           dc.ValidTo >= now &&
                           (dc.UsageLimit == null || dc.UsedCount < dc.UsageLimit))
                .OrderBy(dc => dc.ValidTo)
                .ToListAsync();
        }

        public async Task<bool> IsValidDiscountCodeAsync(string code, decimal orderAmount)
        {
            var now = DateTime.Now;
            var discountCode = await _dbSet.FirstOrDefaultAsync(dc => dc.Code == code);

            if (discountCode == null || !discountCode.IsActive)
                return false;

            if (discountCode.ValidFrom > now || discountCode.ValidTo < now)
                return false;

            if (discountCode.MinimumOrderAmount.HasValue && orderAmount < discountCode.MinimumOrderAmount.Value)
                return false;

            if (discountCode.UsageLimit.HasValue && discountCode.UsedCount >= discountCode.UsageLimit.Value)
                return false;

            return true;
        }

        public async Task IncrementUsageCountAsync(int discountCodeId)
        {
            var discountCode = await _dbSet.FindAsync(discountCodeId);
            if (discountCode != null)
            {
                discountCode.UsedCount++;
            }
        }

        public async Task<IEnumerable<DiscountCode>> GetExpiringCodesAsync(int daysUntilExpiry = 7)
        {
            var futureDate = DateTime.Now.AddDays(daysUntilExpiry);
            return await _dbSet
                .Where(dc => dc.IsActive && dc.ValidTo <= futureDate && dc.ValidTo >= DateTime.Now)
                .OrderBy(dc => dc.ValidTo)
                .ToListAsync();
        }
    }
}
