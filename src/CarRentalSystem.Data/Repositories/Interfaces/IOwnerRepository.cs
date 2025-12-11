using CarRentalSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface IOwnerRepository : IRepository<Owner>
    {
        Task<IEnumerable<Owner>> GetAllOwnersAsync();
        Task<Owner?> GetOwnerByUserIdAsync(int userId);
        Task<IEnumerable<Owner>> GetPendingOwnersAsync();
        Task<IEnumerable<Owner>> GetVerifiedOwnersAsync();
        Task<Owner?> GetOwnerWithCarsAsync(int ownerId);
    }
}
