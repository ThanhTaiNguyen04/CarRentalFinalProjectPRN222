using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly IDashboardService _dashboardService;
        private readonly IBookingService _bookingService;
        private readonly IUserService _userService;

        public DashboardModel(IDashboardService dashboardService, IBookingService bookingService, IUserService userService)
        {
            _dashboardService = dashboardService;
            _bookingService = bookingService;
            _userService = userService;
        }

        public DashboardStatsDto? AdminStats { get; set; }
        public List<CarListDto> TopRatedCars { get; set; } = new();
        public List<BookingDto> RecentBookings { get; set; } = new();
        public List<UserDto> RecentUsers { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToPage("/Index");
            }

            AdminStats = await _dashboardService.GetDashboardStatsAsync();
            TopRatedCars = AdminStats?.TopRatedCars ?? new List<CarListDto>();
            RecentBookings = AdminStats?.RecentBookings.Take(10).ToList() ?? new List<BookingDto>();
            
            // Get recent users
            var allUsers = await _userService.GetAllUsersAsync();
            RecentUsers = allUsers.OrderByDescending(u => u.CreatedAt).Take(5).ToList();

            return Page();
        }
    }
}
