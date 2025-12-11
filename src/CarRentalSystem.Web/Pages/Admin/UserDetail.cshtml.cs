using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CarRentalSystem.Services.Interfaces;
using CarRentalSystem.Services.DTOs;

namespace CarRentalSystem.Web.Pages.Admin
{
    public class UserDetailModel : PageModel
    {
        private readonly IUserService _userService;

        public UserDetailModel(IUserService userService)
        {
            _userService = userService;
        }

        public UserDto? UserInfo { get; set; }
        public List<BookingDto> UserBookings { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Check if user is Admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToPage("/Index");
            }

            UserInfo = await _userService.GetUserByIdAsync(id);
            if (UserInfo == null)
            {
                return Page();
            }

            // Get user's bookings
            UserBookings = (await _userService.GetUserBookingsAsync(id)).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            // Check if user is Admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToPage("/Index");
            }

            var success = await _userService.DeleteUserAsync(id);
            if (!success)
            {
                TempData["Error"] = "Không thể xóa người dùng (không tồn tại hoặc là Admin)";
                return RedirectToPage("/Admin/Users");
            }

            TempData["Success"] = "Đã xóa người dùng thành công";

            return RedirectToPage("/Admin/Users");
        }
    }
}
