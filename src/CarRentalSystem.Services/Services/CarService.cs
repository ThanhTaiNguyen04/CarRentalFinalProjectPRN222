using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class CarService : ICarService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CarService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CarListDto>> GetAllCarsAsync()
        {
            var cars = await _unitOfWork.Cars.Query()
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Include(c => c.Reviews)
                .ToListAsync();

            var carDtos = _mapper.Map<IEnumerable<CarListDto>>(cars);

            // Calculate average ratings
            foreach (var car in carDtos)
            {
                var originalCar = cars.First(c => c.CarId == car.CarId);
                car.AverageRating = originalCar.Reviews.Any()
                    ? originalCar.Reviews.Average(r => r.Rating)
                    : 0;
            }

            return carDtos;
        }

        public async Task<IEnumerable<CarListDto>> GetAvailableCarsAsync()
        {
            var cars = await _unitOfWork.Cars.GetAvailableCarsAsync();
            var carDtos = _mapper.Map<IEnumerable<CarListDto>>(cars);

            foreach (var car in carDtos)
            {
                car.AverageRating = (double)await _unitOfWork.Cars.GetAverageRatingAsync(car.CarId);
            }

            return carDtos;
        }

        public async Task<IEnumerable<CarListDto>> GetCarsByCategoryAsync(int categoryId)
        {
            var cars = await _unitOfWork.Cars.GetCarsByCategoryAsync(categoryId);
            var carDtos = _mapper.Map<IEnumerable<CarListDto>>(cars);

            foreach (var car in carDtos)
            {
                car.AverageRating = (double)await _unitOfWork.Cars.GetAverageRatingAsync(car.CarId);
            }

            return carDtos;
        }

        public async Task<IEnumerable<CarListDto>> SearchCarsAsync(CarSearchDto searchDto)
        {
            var cars = await _unitOfWork.Cars.SearchCarsAsync(
                searchDto.Brand,
                searchDto.Model,
                searchDto.Year,
                searchDto.MaxDailyRate
            );

            // Filter by availability if dates provided
            if (searchDto.PickupDate.HasValue && searchDto.ReturnDate.HasValue)
            {
                var availableCars = new List<Car>();
                foreach (var car in cars)
                {
                    if (await _unitOfWork.Cars.IsCarAvailableAsync(car.CarId, searchDto.PickupDate.Value, searchDto.ReturnDate.Value))
                    {
                        availableCars.Add(car);
                    }
                }
                cars = availableCars;
            }

            var carDtos = _mapper.Map<IEnumerable<CarListDto>>(cars);

            foreach (var car in carDtos)
            {
                car.AverageRating = (double)await _unitOfWork.Cars.GetAverageRatingAsync(car.CarId);
            }

            return carDtos;
        }

        public async Task<CarDto?> GetCarByIdAsync(int carId)
        {
            var car = await _unitOfWork.Cars.GetCarWithDetailsAsync(carId);
            if (car == null)
                return null;

            var carDto = _mapper.Map<CarDto>(car);
            carDto.AverageRating = car.Reviews.Any() ? car.Reviews.Average(r => r.Rating) : 0;
            carDto.ReviewCount = car.Reviews.Count;

            // Load owner information
            if (car.OwnerId.HasValue && car.Owner != null)
            {
                carDto.OwnerName = car.Owner.FullName;
                carDto.OwnerEmail = car.Owner.Email;
                carDto.OwnerPhone = car.Owner.PhoneNumber;
                carDto.OwnerRating = (double)(car.Owner.Rating ?? 0M);
                carDto.OwnerTotalTrips = car.Owner.TotalTrips;
            }

            return carDto;
        }

        public async Task<CarDto> CreateCarAsync(CreateCarDto createCarDto)
        {
            var car = _mapper.Map<Car>(createCarDto);
            await _unitOfWork.Cars.AddAsync(car);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CarDto>(car);
        }

        public async Task<bool> UpdateCarAsync(int carId, UpdateCarDto updateCarDto)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(carId);
            if (car == null)
                return false;

            _mapper.Map(updateCarDto, car);
            _unitOfWork.Cars.Update(car);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCarAsync(int carId)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(carId);
            if (car == null)
                return false;

            _unitOfWork.Cars.Delete(car);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateCarStatusAsync(int carId, string status)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(carId);
            if (car == null)
                return false;

            car.Status = status;
            car.UpdatedAt = DateTime.Now;
            _unitOfWork.Cars.Update(car);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate)
        {
            return await _unitOfWork.Cars.IsCarAvailableAsync(carId, pickupDate, returnDate);
        }
    }
}
