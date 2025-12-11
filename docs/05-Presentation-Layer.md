# 5️⃣ PRESENTATION LAYER IMPLEMENTATION

## 📋 Mục Lục
- [Overview](#overview)
- [Project Structure](#project-structure)
- [Authentication System](#authentication-system)
- [Layout & Navigation](#layout--navigation)
- [Home Page](#home-page)
- [Car Management Pages](#car-management-pages)
- [Booking Flow Pages](#booking-flow-pages)
- [Dashboard Pages](#dashboard-pages)
- [Testing](#testing)

---

## 🎯 OVERVIEW

### Layer Responsibilities
✅ User interface (HTML, CSS, JavaScript)  
✅ User input handling  
✅ Display data từ Services  
✅ Client-side validation  
✅ Session management  

### Technology Stack
- **Razor Pages** (ASP.NET Core 8.0)
- **Bootstrap 5** (UI Framework)
- **jQuery** (JavaScript)
- **Font Awesome** (Icons)

---

## 📁 PROJECT STRUCTURE

### Pages Folder Organization

```
Pages/
├── Account/
│   ├── Login.cshtml
│   ├── Login.cshtml.cs
│   ├── Register.cshtml
│   ├── Register.cshtml.cs
│   ├── Logout.cshtml.cs
│   └── Profile.cshtml
├── Admin/
│   ├── Cars/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   ├── Bookings/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   └── Users/
│       └── Index.cshtml
├── Cars/
│   ├── Index.cshtml          # Browse cars
│   ├── Details.cshtml         # Car details
│   └── Search.cshtml          # Search results
├── Bookings/
│   ├── Create.cshtml          # New booking
│   ├── MyBookings.cshtml      # User's bookings
│   ├── Details.cshtml         # Booking details
│   └── Confirmation.cshtml    # Booking success
├── Payments/
│   ├── Process.cshtml
│   └── Receipt.cshtml
├── Dashboard/
│   └── Index.cshtml           # Admin dashboard
├── Shared/
│   ├── _Layout.cshtml
│   ├── _LoginPartial.cshtml
│   └── _ValidationScriptsPartial.cshtml
├── Index.cshtml               # Home page
├── Error.cshtml
├── _ViewImports.cshtml
└── _ViewStart.cshtml
```

---

## 🔐 AUTHENTICATION SYSTEM

### Login Page

**File:** `src/CarRentalSystem.Web/Pages/Account/Login.cshtml.cs`

```csharp
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace CarRentalSystem.Web.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _authService;

        public LoginModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public LoginDTO Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public void OnGet(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _authService.LoginAsync(Input);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return Page();
            }

            // Store user info in session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role);

            // Redirect based on role
            if (user.Role == "Admin" || user.Role == "Staff")
            {
                return RedirectToPage("/Dashboard/Index");
            }

            return LocalRedirect(returnUrl);
        }
    }
}
```

**File:** `src/CarRentalSystem.Web/Pages/Account/Login.cshtml`

```html
@page
@model LoginModel
@{
    ViewData["Title"] = "Login";
}

<div class="container">
    <div class="row justify-content-center mt-5">
        <div class="col-md-6 col-lg-5">
            <div class="card shadow">
                <div class="card-body p-5">
                    <div class="text-center mb-4">
                        <i class="fas fa-car fa-3x text-primary mb-3"></i>
                        <h2 class="fw-bold">Welcome Back</h2>
                        <p class="text-muted">Sign in to your account</p>
                    </div>

                    <form method="post">
                        <div asp-validation-summary="All" class="text-danger mb-3"></div>

                        <div class="mb-3">
                            <label asp-for="Input.Email" class="form-label">Email Address</label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="fas fa-envelope"></i></span>
                                <input asp-for="Input.Email" class="form-control" placeholder="your@email.com" />
                            </div>
                            <span asp-validation-for="Input.Email" class="text-danger small"></span>
                        </div>

                        <div class="mb-3">
                            <label asp-for="Input.Password" class="form-label">Password</label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="fas fa-lock"></i></span>
                                <input asp-for="Input.Password" type="password" class="form-control" placeholder="••••••••" />
                            </div>
                            <span asp-validation-for="Input.Password" class="text-danger small"></span>
                        </div>

                        <div class="mb-3 form-check">
                            <input asp-for="Input.RememberMe" type="checkbox" class="form-check-input" />
                            <label asp-for="Input.RememberMe" class="form-check-label">Remember me</label>
                        </div>

                        <button type="submit" class="btn btn-primary w-100 mb-3">
                            <i class="fas fa-sign-in-alt me-2"></i>Sign In
                        </button>

                        <div class="text-center">
                            <p class="mb-0">Don't have an account? <a asp-page="Register" class="text-primary fw-bold">Register here</a></p>
                        </div>
                    </form>
                </div>
            </div>

            <div class="text-center mt-3">
                <small class="text-muted">
                    <strong>Test Account:</strong> admin@carrental.com / Admin@123
                </small>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

### Register Page

**File:** `src/CarRentalSystem.Web/Pages/Account/Register.cshtml.cs`

```csharp
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace CarRentalSystem.Web.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _authService;

        public RegisterModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public CreateUserDTO Input { get; set; } = new();

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Input.Password != ConfirmPassword)
            {
                ModelState.AddModelError(nameof(ConfirmPassword), "Passwords do not match.");
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var user = await _authService.RegisterAsync(Input);

                TempData["SuccessMessage"] = "Registration successful! Please login.";
                return RedirectToPage("Login");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}
```

**File:** `src/CarRentalSystem.Web/Pages/Account/Register.cshtml`

```html
@page
@model RegisterModel
@{
    ViewData["Title"] = "Register";
}

<div class="container">
    <div class="row justify-content-center mt-5">
        <div class="col-md-8 col-lg-6">
            <div class="card shadow">
                <div class="card-body p-5">
                    <div class="text-center mb-4">
                        <i class="fas fa-user-plus fa-3x text-primary mb-3"></i>
                        <h2 class="fw-bold">Create Account</h2>
                        <p class="text-muted">Join us today and start renting!</p>
                    </div>

                    <form method="post">
                        <div asp-validation-summary="All" class="text-danger mb-3"></div>

                        <div class="row">
                            <div class="col-md-12 mb-3">
                                <label asp-for="Input.FullName" class="form-label">Full Name</label>
                                <input asp-for="Input.FullName" class="form-control" placeholder="John Doe" />
                                <span asp-validation-for="Input.FullName" class="text-danger small"></span>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-6 mb-3">
                                <label asp-for="Input.Email" class="form-label">Email Address</label>
                                <input asp-for="Input.Email" class="form-control" placeholder="your@email.com" />
                                <span asp-validation-for="Input.Email" class="text-danger small"></span>
                            </div>
                            <div class="col-md-6 mb-3">
                                <label asp-for="Input.PhoneNumber" class="form-label">Phone Number</label>
                                <input asp-for="Input.PhoneNumber" class="form-control" placeholder="0123456789" />
                                <span asp-validation-for="Input.PhoneNumber" class="text-danger small"></span>
                            </div>
                        </div>

                        <div class="mb-3">
                            <label asp-for="Input.Address" class="form-label">Address</label>
                            <input asp-for="Input.Address" class="form-control" placeholder="Your address" />
                            <span asp-validation-for="Input.Address" class="text-danger small"></span>
                        </div>

                        <div class="row">
                            <div class="col-md-6 mb-3">
                                <label asp-for="Input.DateOfBirth" class="form-label">Date of Birth</label>
                                <input asp-for="Input.DateOfBirth" type="date" class="form-control" />
                                <span asp-validation-for="Input.DateOfBirth" class="text-danger small"></span>
                            </div>
                            <div class="col-md-6 mb-3">
                                <label asp-for="Input.DriverLicenseNumber" class="form-label">Driver License</label>
                                <input asp-for="Input.DriverLicenseNumber" class="form-control" placeholder="B2-123456789" />
                                <span asp-validation-for="Input.DriverLicenseNumber" class="text-danger small"></span>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-6 mb-3">
                                <label asp-for="Input.Password" class="form-label">Password</label>
                                <input asp-for="Input.Password" type="password" class="form-control" />
                                <span asp-validation-for="Input.Password" class="text-danger small"></span>
                            </div>
                            <div class="col-md-6 mb-3">
                                <label asp-for="ConfirmPassword" class="form-label">Confirm Password</label>
                                <input asp-for="ConfirmPassword" type="password" class="form-control" />
                                <span asp-validation-for="ConfirmPassword" class="text-danger small"></span>
                            </div>
                        </div>

                        <button type="submit" class="btn btn-primary w-100 mb-3">
                            <i class="fas fa-user-check me-2"></i>Create Account
                        </button>

                        <div class="text-center">
                            <p class="mb-0">Already have an account? <a asp-page="Login" class="text-primary fw-bold">Login here</a></p>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

### Logout Handler

**File:** `src/CarRentalSystem.Web/Pages/Account/Logout.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}
```

---

## 🎨 LAYOUT & NAVIGATION

### Main Layout

**File:** `src/CarRentalSystem.Web/Pages/Shared/_Layout.cshtml`

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - Car Rental System</title>
    
    <!-- Google Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&family=Poppins:wght@400;500;600;700&display=swap" rel="stylesheet">
    
    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
    
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    
    <!-- Custom CSS -->
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
    
    @await RenderSectionAsync("Styles", required: false)
</head>
<body>
    <!-- Navigation Bar -->
    <nav class="navbar navbar-expand-lg navbar-dark bg-primary shadow-sm">
        <div class="container">
            <a class="navbar-brand d-flex align-items-center" asp-page="/Index">
                <i class="fas fa-car fa-2x me-2"></i>
                <span class="fs-4 fw-bold">CarRental</span>
            </a>
            
            <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
                <span class="navbar-toggler-icon"></span>
            </button>
            
            <div class="collapse navbar-collapse" id="navbarNav">
                <ul class="navbar-nav ms-auto">
                    <li class="nav-item">
                        <a class="nav-link" asp-page="/Index">
                            <i class="fas fa-home me-1"></i>Home
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" asp-page="/Cars/Index">
                            <i class="fas fa-car me-1"></i>Browse Cars
                        </a>
                    </li>
                    
                    @{
                        var userId = Context.Session.GetInt32("UserId");
                        var userRole = Context.Session.GetString("UserRole");
                        var userName = Context.Session.GetString("UserName");
                    }
                    
                    @if (userId.HasValue)
                    {
                        <li class="nav-item">
                            <a class="nav-link" asp-page="/Bookings/MyBookings">
                                <i class="fas fa-calendar-check me-1"></i>My Bookings
                            </a>
                        </li>
                        
                        @if (userRole == "Admin" || userRole == "Staff")
                        {
                            <li class="nav-item">
                                <a class="nav-link" asp-page="/Dashboard/Index">
                                    <i class="fas fa-chart-line me-1"></i>Dashboard
                                </a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link" asp-page="/Admin/Cars/Index">
                                    <i class="fas fa-cog me-1"></i>Manage Cars
                                </a>
                            </li>
                        }
                        
                        <li class="nav-item dropdown">
                            <a class="nav-link dropdown-toggle" href="#" id="userDropdown" role="button" data-bs-toggle="dropdown">
                                <i class="fas fa-user-circle me-1"></i>@userName
                            </a>
                            <ul class="dropdown-menu dropdown-menu-end">
                                <li><a class="dropdown-item" asp-page="/Account/Profile"><i class="fas fa-user me-2"></i>Profile</a></li>
                                <li><hr class="dropdown-divider"></li>
                                <li><a class="dropdown-item" asp-page="/Account/Logout"><i class="fas fa-sign-out-alt me-2"></i>Logout</a></li>
                            </ul>
                        </li>
                    }
                    else
                    {
                        <li class="nav-item">
                            <a class="nav-link" asp-page="/Account/Login">
                                <i class="fas fa-sign-in-alt me-1"></i>Login
                            </a>
                        </li>
                        <li class="nav-item">
                            <a class="btn btn-outline-light ms-2" asp-page="/Account/Register">
                                <i class="fas fa-user-plus me-1"></i>Register
                            </a>
                        </li>
                    }
                </ul>
            </div>
        </div>
    </nav>

    <!-- Main Content -->
    <main role="main" class="pb-3">
        @if (TempData["SuccessMessage"] != null)
        {
            <div class="container mt-3">
                <div class="alert alert-success alert-dismissible fade show" role="alert">
                    <i class="fas fa-check-circle me-2"></i>@TempData["SuccessMessage"]
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                </div>
            </div>
        }
        
        @if (TempData["ErrorMessage"] != null)
        {
            <div class="container mt-3">
                <div class="alert alert-danger alert-dismissible fade show" role="alert">
                    <i class="fas fa-exclamation-circle me-2"></i>@TempData["ErrorMessage"]
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                </div>
            </div>
        }
        
        @RenderBody()
    </main>

    <!-- Footer -->
    <footer class="footer bg-dark text-white mt-5">
        <div class="container py-5">
            <div class="row">
                <div class="col-md-4 mb-4">
                    <h5 class="fw-bold mb-3">
                        <i class="fas fa-car me-2"></i>CarRental
                    </h5>
                    <p class="text-muted">Premium car rental service with the best vehicles and customer experience.</p>
                    <div class="social-links mt-3">
                        <a href="#" class="text-white me-3"><i class="fab fa-facebook fa-lg"></i></a>
                        <a href="#" class="text-white me-3"><i class="fab fa-twitter fa-lg"></i></a>
                        <a href="#" class="text-white me-3"><i class="fab fa-instagram fa-lg"></i></a>
                    </div>
                </div>
                <div class="col-md-4 mb-4">
                    <h5 class="fw-bold mb-3">Quick Links</h5>
                    <ul class="list-unstyled">
                        <li class="mb-2"><a href="#" class="text-muted text-decoration-none">About Us</a></li>
                        <li class="mb-2"><a asp-page="/Cars/Index" class="text-muted text-decoration-none">Browse Cars</a></li>
                        <li class="mb-2"><a href="#" class="text-muted text-decoration-none">Terms & Conditions</a></li>
                        <li class="mb-2"><a href="#" class="text-muted text-decoration-none">Contact Us</a></li>
                    </ul>
                </div>
                <div class="col-md-4 mb-4">
                    <h5 class="fw-bold mb-3">Contact Info</h5>
                    <p class="text-muted mb-2">
                        <i class="fas fa-map-marker-alt me-2"></i>FPT University, Ho Chi Minh City
                    </p>
                    <p class="text-muted mb-2">
                        <i class="fas fa-phone me-2"></i>+84 123 456 789
                    </p>
                    <p class="text-muted mb-2">
                        <i class="fas fa-envelope me-2"></i>info@carrental.com
                    </p>
                </div>
            </div>
            <hr class="bg-secondary">
            <div class="text-center text-muted">
                <p class="mb-0">&copy; 2025 Car Rental System. All rights reserved. | PRN222 Final Project</p>
            </div>
        </div>
    </footer>

    <!-- Scripts -->
    <script src="https://code.jquery.com/jquery-3.7.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script src="~/lib/signalr/dist/browser/signalr.min.js"></script>
    <script src="~/js/site.js" asp-append-version="true"></script>
    
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

### Custom CSS

**File:** `src/CarRentalSystem.Web/wwwroot/css/site.css`

```css
/* ===== Global Styles ===== */
:root {
    --primary: #2563eb;
    --primary-dark: #1e40af;
    --secondary: #10b981;
    --danger: #ef4444;
    --warning: #f59e0b;
    --light: #f9fafb;
    --dark: #111827;
}

body {
    font-family: 'Inter', sans-serif;
    font-size: 16px;
    line-height: 1.6;
    color: #1f2937;
}

h1, h2, h3, h4, h5, h6 {
    font-family: 'Poppins', sans-serif;
    font-weight: 600;
}

/* ===== Navbar ===== */
.navbar {
    padding: 1rem 0;
}

.navbar-brand {
    font-size: 1.5rem;
}

.nav-link {
    font-weight: 500;
    transition: all 0.3s ease;
}

.nav-link:hover {
    transform: translateY(-2px);
}

/* ===== Cards ===== */
.card {
    border: none;
    border-radius: 1rem;
    transition: all 0.3s ease;
}

.card:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 25px rgba(0,0,0,0.1);
}

/* ===== Buttons ===== */
.btn {
    padding: 0.625rem 1.5rem;
    font-weight: 500;
    border-radius: 0.5rem;
    transition: all 0.3s ease;
}

.btn-primary {
    background-color: var(--primary);
    border-color: var(--primary);
}

.btn-primary:hover {
    background-color: var(--primary-dark);
    border-color: var(--primary-dark);
    transform: translateY(-2px);
    box-shadow: 0 4px 12px rgba(37, 99, 235, 0.4);
}

/* ===== Car Card ===== */
.car-card {
    border-radius: 1rem;
    overflow: hidden;
    transition: all 0.3s ease;
}

.car-card:hover {
    transform: translateY(-8px);
    box-shadow: 0 12px 30px rgba(0,0,0,0.15);
}

.car-card-image {
    width: 100%;
    height: 220px;
    object-fit: cover;
}

.car-card-badge {
    position: absolute;
    top: 1rem;
    right: 1rem;
    background: var(--primary);
    color: white;
    padding: 0.25rem 0.75rem;
    border-radius: 2rem;
    font-size: 0.875rem;
    font-weight: 600;
}

.car-features {
    display: flex;
    gap: 1rem;
    flex-wrap: wrap;
    margin: 1rem 0;
}

.feature-item {
    display: flex;
    align-items: center;
    gap: 0.5rem;
    color: #6b7280;
    font-size: 0.875rem;
}

.price-tag {
    font-size: 1.75rem;
    font-weight: 700;
    color: var(--primary);
}

/* ===== Status Badges ===== */
.status-badge {
    display: inline-block;
    padding: 0.375rem 0.75rem;
    border-radius: 1rem;
    font-size: 0.875rem;
    font-weight: 500;
}

.status-available {
    background-color: #d1fae5;
    color: #065f46;
}

.status-rented {
    background-color: #fef3c7;
    color: #92400e;
}

.status-maintenance {
    background-color: #fee2e2;
    color: #991b1b;
}

.status-pending {
    background-color: #dbeafe;
    color: #1e40af;
}

.status-confirmed {
    background-color: #d1fae5;
    color: #065f46;
}

.status-completed {
    background-color: #e0e7ff;
    color: #3730a3;
}

/* ===== Forms ===== */
.form-control:focus,
.form-select:focus {
    border-color: var(--primary);
    box-shadow: 0 0 0 0.2rem rgba(37, 99, 235, 0.25);
}

/* ===== Footer ===== */
.footer {
    margin-top: auto;
}

.social-links a:hover {
    color: var(--primary) !important;
    transform: scale(1.2);
    transition: all 0.3s ease;
}

/* ===== Animations ===== */
@keyframes fadeIn {
    from {
        opacity: 0;
        transform: translateY(20px);
    }
    to {
        opacity: 1;
        transform: translateY(0);
    }
}

.fade-in {
    animation: fadeIn 0.5s ease-in;
}

/* ===== Dashboard Stats ===== */
.stat-card {
    background: linear-gradient(135deg, var(--primary) 0%, var(--primary-dark) 100%);
    color: white;
    padding: 2rem;
    border-radius: 1rem;
    box-shadow: 0 4px 15px rgba(0,0,0,0.1);
}

.stat-value {
    font-size: 2.5rem;
    font-weight: 700;
}

.stat-label {
    font-size: 0.875rem;
    opacity: 0.9;
}

/* ===== Responsive ===== */
@media (max-width: 768px) {
    .car-card-image {
        height: 180px;
    }
    
    .price-tag {
        font-size: 1.5rem;
    }
}
```

---

## 🏠 HOME PAGE

**File:** `src/CarRentalSystem.Web/Pages/Index.cshtml.cs`

```csharp
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ICarService _carService;

        public IndexModel(ICarService carService)
        {
            _carService = carService;
        }

        public IEnumerable<CarListDTO> FeaturedCars { get; set; } = new List<CarListDTO>();

        public async Task OnGetAsync()
        {
            var cars = await _carService.GetCarsForListingAsync();
            FeaturedCars = cars.Take(6);
        }
    }
}
```

**File:** `src/CarRentalSystem.Web/Pages/Index.cshtml`

```html
@page
@model IndexModel
@{
    ViewData["Title"] = "Home";
}

<!-- Hero Section -->
<section class="hero-section bg-primary text-white py-5">
    <div class="container">
        <div class="row align-items-center">
            <div class="col-lg-6 mb-4 mb-lg-0">
                <h1 class="display-3 fw-bold mb-3">Find Your Perfect Ride</h1>
                <p class="lead mb-4">Rent premium cars at affordable prices. Choose from our wide selection of vehicles.</p>
                <a asp-page="/Cars/Index" class="btn btn-light btn-lg">
                    <i class="fas fa-search me-2"></i>Browse Cars
                </a>
            </div>
            <div class="col-lg-6">
                <img src="/images/hero-car.png" alt="Car" class="img-fluid" style="filter: drop-shadow(0 10px 30px rgba(0,0,0,0.3));">
            </div>
        </div>
    </div>
</section>

<!-- Quick Search -->
<section class="py-5">
    <div class="container">
        <div class="card shadow-lg" style="margin-top: -50px;">
            <div class="card-body p-4">
                <form asp-page="/Cars/Search" method="get">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label fw-semibold">Pickup Date</label>
                            <input type="date" name="pickupDate" class="form-control" required>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-semibold">Return Date</label>
                            <input type="date" name="returnDate" class="form-control" required>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-semibold">Category</label>
                            <select name="categoryId" class="form-select">
                                <option value="">All Categories</option>
                                <option value="1">Economy</option>
                                <option value="2">SUV</option>
                                <option value="3">Luxury</option>
                                <option value="4">Sports</option>
                            </select>
                        </div>
                        <div class="col-md-3">
                            <button type="submit" class="btn btn-primary w-100">
                                <i class="fas fa-search me-2"></i>Search
                            </button>
                        </div>
                    </div>
                </form>
            </div>
        </div>
    </div>
</section>

<!-- Featured Cars -->
<section class="py-5">
    <div class="container">
        <div class="text-center mb-5">
            <h2 class="display-5 fw-bold mb-3">Featured Cars</h2>
            <p class="lead text-muted">Check out our most popular vehicles</p>
        </div>

        <div class="row g-4">
            @foreach (var car in Model.FeaturedCars)
            {
                <div class="col-md-6 col-lg-4">
                    <div class="card car-card shadow-sm h-100">
                        <div class="position-relative">
                            <img src="@(car.MainImageUrl ?? "/images/placeholder-car.jpg")" 
                                 class="car-card-image" alt="@car.Brand @car.Model">
                            <span class="car-card-badge">@car.CategoryName</span>
                        </div>
                        <div class="card-body">
                            <h5 class="card-title fw-bold">@car.Brand @car.Model</h5>
                            <p class="text-muted small mb-3">@car.Year</p>
                            
                            <div class="car-features mb-3">
                                <span class="feature-item">
                                    <i class="fas fa-users"></i> @car.SeatingCapacity seats
                                </span>
                                <span class="feature-item">
                                    <i class="fas fa-cog"></i> @car.TransmissionType
                                </span>
                            </div>

                            <div class="d-flex justify-content-between align-items-center">
                                <div>
                                    <span class="price-tag">@car.DailyRate.ToString("N0") VND</span>
                                    <p class="text-muted small mb-0">/day</p>
                                </div>
                                <a asp-page="/Cars/Details" asp-route-id="@car.CarId" class="btn btn-primary">
                                    View Details
                                </a>
                            </div>
                        </div>
                    </div>
                </div>
            }
        </div>

        <div class="text-center mt-5">
            <a asp-page="/Cars/Index" class="btn btn-outline-primary btn-lg">
                View All Cars <i class="fas fa-arrow-right ms-2"></i>
            </a>
        </div>
    </div>
</section>

<!-- Features -->
<section class="py-5 bg-light">
    <div class="container">
        <div class="row g-4">
            <div class="col-md-4 text-center">
                <div class="mb-3">
                    <i class="fas fa-shield-alt fa-3x text-primary"></i>
                </div>
                <h4 class="fw-bold">Safe & Secure</h4>
                <p class="text-muted">All our vehicles are regularly maintained and insured</p>
            </div>
            <div class="col-md-4 text-center">
                <div class="mb-3">
                    <i class="fas fa-hand-holding-usd fa-3x text-primary"></i>
                </div>
                <h4 class="fw-bold">Best Prices</h4>
                <p class="text-muted">Competitive rates with no hidden fees</p>
            </div>
            <div class="col-md-4 text-center">
                <div class="mb-3">
                    <i class="fas fa-headset fa-3x text-primary"></i>
                </div>
                <h4 class="fw-bold">24/7 Support</h4>
                <p class="text-muted">Our team is always ready to help you</p>
            </div>
        </div>
    </div>
</section>
```

---

*Tài liệu tiếp tục ở phần tiếp theo với Car Management, Booking Flow, và Dashboard pages...*

## 📝 CHECKLIST (Part 1)

- [ ] ✅ Login page implemented
- [ ] ✅ Register page implemented
- [ ] ✅ Logout functionality
- [ ] ✅ Session management
- [ ] ✅ Main layout with navigation
- [ ] ✅ Custom CSS styles
- [ ] ✅ Home page with hero section
- [ ] ✅ Featured cars display

---

## 🎯 TIẾP THEO

Trong phần tiếp theo sẽ bao gồm:
- Car Management Pages (Browse, Details, Admin CRUD)
- Booking Flow (Create, Confirmation, My Bookings)
- Dashboard với Charts & Statistics

---

**Estimated Time:** 4-6 giờ  
**Difficulty:** ⭐⭐⭐⭐ Hard

💡 **Tip:** Test từng page sau khi implement để đảm bảo UI/UX flow mượt mà!
