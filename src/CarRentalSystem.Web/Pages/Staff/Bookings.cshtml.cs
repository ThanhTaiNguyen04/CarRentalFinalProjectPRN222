using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CarRentalSystem.Services.Interfaces;
using CarRentalSystem.Services.DTOs;

namespace CarRentalSystem.Web.Pages.Staff
{
    public class BookingsModel : PageModel
    {
        private readonly IBookingService _bookingService;

        public BookingsModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public List<BookingDto> AllBookings { get; set; } = new();
        public List<BookingDto> FilteredBookings { get; set; } = new();
        
        [BindProperty(SupportsGet = true)]
        public string? Status { get; set; }

        public int PendingCount { get; set; }
        public int ConfirmedCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check if user is Staff or Admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Staff" && userRole != "Admin")
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập trang này";
                return RedirectToPage("/Index");
            }

            // Get all bookings
            var bookingsResult = await _bookingService.GetAllBookingsAsync();
            AllBookings = bookingsResult.ToList();

            // Calculate counts
            PendingCount = AllBookings.Count(b => b.Status == "Pending");
            ConfirmedCount = AllBookings.Count(b => b.Status == "Confirmed");
            CompletedCount = AllBookings.Count(b => b.Status == "Completed");
            CancelledCount = AllBookings.Count(b => b.Status == "Cancelled");

            // Filter by status
            if (!string.IsNullOrEmpty(Status))
            {
                FilteredBookings = AllBookings.Where(b => b.Status == Status).ToList();
            }
            else
            {
                FilteredBookings = AllBookings;
            }

            // Sort by CreatedAt descending (newest first)
            FilteredBookings = FilteredBookings.OrderByDescending(b => b.CreatedAt).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(int bookingId)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(bookingId);
                if (booking == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đơn thuê xe";
                    return RedirectToPage();
                }

                if (booking.Status != "Pending")
                {
                    TempData["ErrorMessage"] = "Chỉ có thể duyệt đơn đang chờ xác nhận";
                    return RedirectToPage();
                }

                await _bookingService.UpdateBookingStatusAsync(bookingId, "Confirmed");
                TempData["SuccessMessage"] = $"Đã duyệt đơn thuê xe #{bookingId}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(int bookingId)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(bookingId);
                if (booking == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đơn thuê xe";
                    return RedirectToPage();
                }

                if (booking.Status != "Pending")
                {
                    TempData["ErrorMessage"] = "Chỉ có thể từ chối đơn đang chờ xác nhận";
                    return RedirectToPage();
                }

                await _bookingService.UpdateBookingStatusAsync(bookingId, "Cancelled");
                TempData["SuccessMessage"] = $"Đã từ chối đơn thuê xe #{bookingId}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCompleteAsync(int bookingId)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(bookingId);
                if (booking == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đơn thuê xe";
                    return RedirectToPage();
                }

                if (booking.Status != "Confirmed")
                {
                    TempData["ErrorMessage"] = "Chỉ có thể hoàn thành đơn đã được xác nhận";
                    return RedirectToPage();
                }

                await _bookingService.UpdateBookingStatusAsync(bookingId, "Completed");
                TempData["SuccessMessage"] = $"Đã hoàn thành đơn thuê xe #{bookingId}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}
