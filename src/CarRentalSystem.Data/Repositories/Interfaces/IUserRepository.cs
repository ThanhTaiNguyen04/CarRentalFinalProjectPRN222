using CarRentalSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetCustomersAsync();
        Task<IEnumerable<User>> GetAdminsAsync();
        Task<bool> EmailExistsAsync(string email);
        Task<IEnumerable<User>> SearchUsersAsync(string searchTerm);
    }
}
