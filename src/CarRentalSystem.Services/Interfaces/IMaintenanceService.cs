using CarRentalSystem.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IMaintenanceService
    {
        Task<IEnumerable<MaintenanceRecordDto>> GetMaintenanceRecordsByCarIdAsync(int carId);
        Task<IEnumerable<MaintenanceRecordDto>> GetUpcomingMaintenanceAsync();
        Task<MaintenanceRecordDto?> GetMaintenanceRecordByIdAsync(int maintenanceId);
        Task<MaintenanceRecordDto> CreateMaintenanceRecordAsync(CreateMaintenanceRecordDto createMaintenanceRecordDto);
        Task<bool> DeleteMaintenanceRecordAsync(int maintenanceId);
        Task<decimal> GetTotalMaintenanceCostByCarIdAsync(int carId);
    }
}
