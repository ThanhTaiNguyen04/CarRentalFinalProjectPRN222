using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetCustomersAsync()
        {
            return await _dbSet
                .Where(u => u.Role == "Customer")
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetAdminsAsync()
        {
            return await _dbSet
                .Where(u => u.Role == "Admin" || u.Role == "Staff")
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> SearchUsersAsync(string searchTerm)
        {
            return await _dbSet
                .Where(u => u.FullName.Contains(searchTerm) ||
                           u.Email.Contains(searchTerm) ||
                           u.PhoneNumber.Contains(searchTerm))
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }
    }
}
