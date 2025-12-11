using CarRentalSystem.Services.DTOs;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<DashboardStatsDto> GetUserDashboardStatsAsync(int userId);
    }
}
