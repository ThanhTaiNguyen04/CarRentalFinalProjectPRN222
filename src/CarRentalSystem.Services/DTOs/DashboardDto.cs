using System;
using System.Collections.Generic;

namespace CarRentalSystem.Services.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int RentedCars { get; set; }
        public int MaintenanceCars { get; set; }
        public int TotalBookings { get; set; }
        public int ActiveBookings { get; set; }
        public int PendingBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<RevenueByMonthDto> RevenueByMonth { get; set; } = new();
        public List<BookingsByStatusDto> BookingsByStatus { get; set; } = new();
        public List<CarListDto> TopRatedCars { get; set; } = new();
        public List<BookingDto> RecentBookings { get; set; } = new();
    }

    public class RevenueByMonthDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int BookingCount { get; set; }
    }

    public class BookingsByStatusDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Percentage { get; set; }
    }

    // User Dashboard Stats
    public class UserDashboardStatsDto
    {
        public int TotalBookings { get; set; }
        public int ActiveBookings { get; set; }
        public decimal TotalSpent { get; set; }
        public int ReviewsGiven { get; set; }
    }

    // Admin Dashboard Stats
    public class AdminDashboardStatsDto
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int TotalBookings { get; set; }
        public int ActiveBookings { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<MonthlyRevenueDto> MonthlyRevenue { get; set; } = new();
        public List<BookingStatusCountDto> BookingsByStatus { get; set; } = new();
    }

    public class MonthlyRevenueDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }

    public class BookingStatusCountDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
