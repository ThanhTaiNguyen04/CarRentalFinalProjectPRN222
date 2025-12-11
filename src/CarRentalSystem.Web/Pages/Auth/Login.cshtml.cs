using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Web.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _authService;

        public LoginModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public bool RememberMe { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Check if already logged in
            if (HttpContext.Session.GetString("UserId") != null)
            {
                Response.Redirect("/Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var loginDto = new LoginDto
                {
                    Email = Email,
                    Password = Password
                };

                var response = await _authService.LoginAsync(loginDto);

                if (response == null || !response.Success || response.User == null)
                {
                    ErrorMessage = "Invalid email or password";
                    return Page();
                }

                // Set session
                HttpContext.Session.SetString("UserId", response.UserId.ToString());
                HttpContext.Session.SetString("UserName", response.FullName);
                HttpContext.Session.SetString("UserEmail", response.Email);
                HttpContext.Session.SetString("UserRole", response.Role);

                // Redirect based on role
                if (response.Role == "Admin")
                {
                    return RedirectToPage("/Admin/Dashboard");
                }
                else if (response.Role == "Staff")
                {
                    return RedirectToPage("/Staff/Bookings");
                }
                else
                {
                    return RedirectToPage("/Index");
                }
            }
            catch (Exception)
            {
                ErrorMessage = "An error occurred during login. Please try again.";
                return Page();
            }
        }
    }
}
