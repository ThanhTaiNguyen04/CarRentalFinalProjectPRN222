using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class OwnerRepository : Repository<Owner>, IOwnerRepository
    {
        public OwnerRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Owner>> GetAllOwnersAsync()
        {
            return await _dbSet
                .Include(o => o.Cars)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Owner?> GetOwnerByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(o => o.Cars)
                .FirstOrDefaultAsync(o => o.OwnerId == userId);
        }

        public async Task<IEnumerable<Owner>> GetPendingOwnersAsync()
        {
            return await _dbSet
                .Where(o => o.IsVerified == false)
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Owner>> GetVerifiedOwnersAsync()
        {
            return await _dbSet
                .Include(o => o.Cars)
                .Where(o => o.IsVerified == true)
                .OrderByDescending(o => o.Rating)
                .ToListAsync();
        }

        public async Task<Owner?> GetOwnerWithCarsAsync(int ownerId)
        {
            return await _dbSet
                .Include(o => o.Cars)
                    .ThenInclude(c => c.CarImages)
                .Include(o => o.Cars)
                    .ThenInclude(c => c.Category)
                .FirstOrDefaultAsync(o => o.OwnerId == ownerId);
        }
    }
}
