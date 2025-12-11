using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CarRentalSystem.Services.Interfaces;
using CarRentalSystem.Services.DTOs;

namespace CarRentalSystem.Web.Pages.Admin
{
    public class UsersModel : PageModel
    {
        private readonly IUserService _userService;

        public UsersModel(IUserService userService)
        {
            _userService = userService;
        }

        public List<UserDto> Users { get; set; } = new();
        public List<UserDto> FilteredUsers { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? RoleFilter { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check if user is Admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
            {
                return RedirectToPage("/Index");
            }

            // Get all users
            Users = (await _userService.GetAllUsersAsync()).ToList();

            // Apply filters
            FilteredUsers = Users;

            if (!string.IsNullOrWhiteSpace(RoleFilter))
            {
                FilteredUsers = FilteredUsers.Where(u => u.Role == RoleFilter).ToList();
            }

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                FilteredUsers = FilteredUsers.Where(u =>
                    (u.FullName != null && u.FullName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                    (u.Email != null && u.Email.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                    (u.PhoneNumber != null && u.PhoneNumber.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            // Sort by created date descending
            FilteredUsers = FilteredUsers.OrderByDescending(u => u.CreatedAt).ToList();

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
                return RedirectToPage();
            }

            TempData["Success"] = "Đã xóa người dùng thành công";

            return RedirectToPage();
        }
    }
}
