using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Bookings
{
    public class DetailsModel : PageModel
    {
        private readonly IBookingService _bookingService;

        public DetailsModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public BookingDto Booking { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Check if booking belongs to current user
            if (booking.UserId != int.Parse(userId))
            {
                return Forbid();
            }

            Booking = booking;
            return Page();
        }

        public async Task<IActionResult> OnPostCancelAsync(int bookingId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            await _bookingService.CancelBookingAsync(bookingId);
            TempData["SuccessMessage"] = "Đã hủy booking thành công!";
            
            return RedirectToPage("/Bookings/MyBookings");
        }
    }
}
