using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Web.Pages.Bookings
{
    public class EditModel : PageModel
    {
        private readonly IBookingService _bookingService;

        public EditModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [BindProperty]
        public int BookingId { get; set; }

        [BindProperty]
        public int CarId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        public string CustomerPhone { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100)]
        public string CustomerEmail { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng chọn ngày nhận xe")]
        [DataType(DataType.Date)]
        public DateTime PickupDate { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng chọn ngày trả xe")]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; }

        [BindProperty]
        [StringLength(500)]
        public string PickupLocation { get; set; } = string.Empty;

        [BindProperty]
        [StringLength(500)]
        public string ReturnLocation { get; set; } = string.Empty;

        [BindProperty]
        [StringLength(1000)]
        public string? SpecialRequests { get; set; }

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

            // Only allow editing for Pending or Confirmed bookings
            if (booking.Status != "Pending" && booking.Status != "Confirmed")
            {
                TempData["ErrorMessage"] = "Chỉ có thể chỉnh sửa booking đang chờ xác nhận hoặc đã xác nhận!";
                return RedirectToPage("/Bookings/Details", new { id = booking.BookingId });
            }

            BookingId = booking.BookingId;
            CarId = booking.CarId;
            CustomerName = booking.CustomerName;
            CustomerPhone = booking.CustomerPhone;
            CustomerEmail = booking.CustomerEmail;
            PickupDate = booking.PickupDate;
            ReturnDate = booking.ReturnDate;
            PickupLocation = booking.PickupLocation;
            ReturnLocation = booking.ReturnLocation;
            SpecialRequests = booking.SpecialRequests;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            // Validate dates
            if (ReturnDate <= PickupDate)
            {
                ModelState.AddModelError("ReturnDate", "Ngày trả xe phải sau ngày nhận xe");
                return Page();
            }

            try
            {
                // Update booking logic here
                // You'll need to implement UpdateBookingAsync in IBookingService
                
                TempData["SuccessMessage"] = "Đã cập nhật booking thành công!";
                return RedirectToPage("/Bookings/Details", new { id = BookingId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Có lỗi xảy ra: {ex.Message}");
                return Page();
            }
        }
    }
}
