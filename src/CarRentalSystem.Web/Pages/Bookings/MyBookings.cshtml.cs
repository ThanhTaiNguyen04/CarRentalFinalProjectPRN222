using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Bookings
{
    public class MyBookingsModel : PageModel
    {
        private readonly IBookingService _bookingService;

        public MyBookingsModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public List<BookingDto> Bookings { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            Bookings = (await _bookingService.GetBookingsByUserIdAsync(int.Parse(userId))).ToList();
            
            return Page();
        }
    }
}
