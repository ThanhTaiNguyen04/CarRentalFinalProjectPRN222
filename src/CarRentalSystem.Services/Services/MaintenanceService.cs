using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class MaintenanceService : IMaintenanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MaintenanceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MaintenanceRecordDto>> GetMaintenanceRecordsByCarIdAsync(int carId)
        {
            var records = await _unitOfWork.MaintenanceRecords.GetRecordsByCarIdAsync(carId);
            return _mapper.Map<IEnumerable<MaintenanceRecordDto>>(records);
        }

        public async Task<IEnumerable<MaintenanceRecordDto>> GetUpcomingMaintenanceAsync()
        {
            var records = await _unitOfWork.MaintenanceRecords.GetUpcomingMaintenanceAsync();
            return _mapper.Map<IEnumerable<MaintenanceRecordDto>>(records);
        }

        public async Task<MaintenanceRecordDto?> GetMaintenanceRecordByIdAsync(int maintenanceId)
        {
            var record = await _unitOfWork.MaintenanceRecords.GetByIdAsync(maintenanceId);
            if (record == null)
                return null;

            return _mapper.Map<MaintenanceRecordDto>(record);
        }

        public async Task<MaintenanceRecordDto> CreateMaintenanceRecordAsync(CreateMaintenanceRecordDto createMaintenanceRecordDto)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(createMaintenanceRecordDto.CarId);
            if (car == null)
                throw new Exception("Car not found");

            var maintenanceRecord = _mapper.Map<MaintenanceRecord>(createMaintenanceRecordDto);
            await _unitOfWork.MaintenanceRecords.AddAsync(maintenanceRecord);

            // Update car status to Maintenance if currently available
            if (car.Status == "Available")
            {
                car.Status = "Maintenance";
                car.UpdatedAt = DateTime.Now;
                _unitOfWork.Cars.Update(car);
            }

            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<MaintenanceRecordDto>(maintenanceRecord);
        }

        public async Task<bool> DeleteMaintenanceRecordAsync(int maintenanceId)
        {
            var record = await _unitOfWork.MaintenanceRecords.GetByIdAsync(maintenanceId);
            if (record == null)
                return false;

            _unitOfWork.MaintenanceRecords.Delete(record);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<decimal> GetTotalMaintenanceCostByCarIdAsync(int carId)
        {
            return await _unitOfWork.MaintenanceRecords.GetTotalMaintenanceCostAsync(carId);
        }
    }
}
