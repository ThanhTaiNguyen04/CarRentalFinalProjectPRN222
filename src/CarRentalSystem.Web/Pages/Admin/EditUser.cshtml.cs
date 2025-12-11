using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CarRentalSystem.Services.Interfaces;
using CarRentalSystem.Services.DTOs;

namespace CarRentalSystem.Web.Pages.Admin
{
    public class EditUserModel : PageModel
    {
        private readonly IUserService _userService;

        public EditUserModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public new UserDto? User { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Check if user is Admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToPage("/Index");
            }

            User = await _userService.GetUserByIdAsync(id);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Check if user is Admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToPage("/Index");
            }

            if (!ModelState.IsValid || User == null)
            {
                return Page();
            }

            var updatedUser = await _userService.UpdateUserAsync(User.UserId, User);
            if (updatedUser == null)
            {
                TempData["Error"] = "Không thể cập nhật người dùng";
                return Page();
            }

            TempData["Success"] = "Đã cập nhật thông tin người dùng thành công";
            return RedirectToPage("/Admin/Users");
        }
    }
}
