using AutoMapper;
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
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DashboardService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var stats = new DashboardStatsDto();

            // Car statistics
            var cars = await _unitOfWork.Cars.GetAllAsync();
            stats.TotalCars = cars.Count();
            stats.AvailableCars = cars.Count(c => c.Status == "Available");
            stats.RentedCars = cars.Count(c => c.Status == "Rented");
            stats.MaintenanceCars = cars.Count(c => c.Status == "Maintenance");

            // Booking statistics
            var bookings = await _unitOfWork.Bookings.GetAllAsync();
            stats.TotalBookings = bookings.Count();
            stats.ActiveBookings = bookings.Count(b => b.Status == "Active" || b.Status == "Confirmed");
            stats.PendingBookings = bookings.Count(b => b.Status == "Pending");
            stats.CompletedBookings = bookings.Count(b => b.Status == "Completed");

            // Customer statistics
            var users = await _unitOfWork.Users.GetAllAsync();
            stats.TotalCustomers = users.Count(u => u.Role == "Customer");
            stats.TotalUsers = users.Count();

            // Revenue statistics
            stats.TotalRevenue = await _unitOfWork.Bookings.GetTotalRevenueAsync();
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            stats.MonthlyRevenue = await _unitOfWork.Bookings.GetTotalRevenueAsync(startOfMonth);

            // Revenue by month (last 6 months)
            stats.RevenueByMonth = await GetRevenueByMonthAsync(6);

            // Bookings by status
            stats.BookingsByStatus = GetBookingsByStatus(bookings);

            // Top rated cars (top 5)
            var topCars = await _unitOfWork.Cars.Query()
                .Include(c => c.Reviews)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Reviews.Any())
                .OrderByDescending(c => c.Reviews.Average(r => r.Rating))
                .Take(5)
                .ToListAsync();
            stats.TopRatedCars = _mapper.Map<List<CarListDto>>(topCars);

            // Recent bookings (last 10)
            var recentBookings = await _unitOfWork.Bookings.Query()
                .Include(b => b.User)
                .Include(b => b.Car)
                .Include(b => b.Payment)
                .OrderByDescending(b => b.CreatedAt)
                .Take(10)
                .ToListAsync();
            stats.RecentBookings = _mapper.Map<List<BookingDto>>(recentBookings);

            return stats;
        }

        public async Task<DashboardStatsDto> GetUserDashboardStatsAsync(int userId)
        {
            var stats = new DashboardStatsDto();

            // User's booking statistics
            var userBookings = await _unitOfWork.Bookings.GetBookingsByUserIdAsync(userId);
            stats.TotalBookings = userBookings.Count();
            stats.ActiveBookings = userBookings.Count(b => b.Status == "Active" || b.Status == "Confirmed");
            stats.CompletedBookings = userBookings.Count(b => b.Status == "Completed");
            stats.PendingBookings = userBookings.Count(b => b.Status == "Pending");

            // User's total spending
            stats.TotalRevenue = userBookings
                .Where(b => b.Status == "Completed" && b.Payment != null && b.Payment.PaymentStatus == "Completed")
                .Sum(b => b.Payment?.Amount ?? 0);

            // Recent bookings
            stats.RecentBookings = _mapper.Map<List<BookingDto>>(userBookings.Take(10));

            return stats;
        }

        private async Task<List<RevenueByMonthDto>> GetRevenueByMonthAsync(int months)
        {
            var result = new List<RevenueByMonthDto>();
            var now = DateTime.Now;

            for (int i = months - 1; i >= 0; i--)
            {
                var month = now.AddMonths(-i);
                var startDate = new DateTime(month.Year, month.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var monthlyRevenue = await _unitOfWork.Bookings.GetTotalRevenueAsync(startDate, endDate);
                var bookings = await _unitOfWork.Bookings.GetBookingsByDateRangeAsync(startDate, endDate);

                result.Add(new RevenueByMonthDto
                {
                    Year = month.Year,
                    Month = month.Month,
                    MonthName = month.ToString("MMM yyyy"),
                    Revenue = monthlyRevenue,
                    BookingCount = bookings.Count()
                });
            }

            return result;
        }

        private List<BookingsByStatusDto> GetBookingsByStatus(IEnumerable<Data.Entities.Booking> bookings)
        {
            var total = bookings.Count();
            if (total == 0)
                return new List<BookingsByStatusDto>();

            var statusGroups = bookings.GroupBy(b => b.Status);

            return statusGroups.Select(g => new BookingsByStatusDto
            {
                Status = g.Key,
                Count = g.Count(),
                Percentage = (decimal)g.Count() / total * 100
            }).ToList();
        }
    }
}
