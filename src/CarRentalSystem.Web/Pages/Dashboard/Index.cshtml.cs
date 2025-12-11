using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly IDashboardService _dashboardService;
        private readonly IBookingService _bookingService;
        private readonly INotificationService _notificationService;

        public IndexModel(
            IDashboardService dashboardService, 
            IBookingService bookingService,
            INotificationService notificationService)
        {
            _dashboardService = dashboardService;
            _bookingService = bookingService;
            _notificationService = notificationService;
        }

        public DashboardStatsDto? UserStats { get; set; }
        public List<BookingDto> RecentBookings { get; set; } = new();
        public List<NotificationDto> Notifications { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            var userIdInt = int.Parse(userId);
            
            UserStats = await _dashboardService.GetUserDashboardStatsAsync(userIdInt);
            
            var allBookings = await _bookingService.GetBookingsByUserIdAsync(userIdInt);
            RecentBookings = allBookings.Take(5).ToList();
            
            Notifications = (await _notificationService.GetNotificationsByUserIdAsync(userIdInt))
                .OrderByDescending(n => n.CreatedAt).Take(5).ToList();

            return Page();
        }
    }
}
