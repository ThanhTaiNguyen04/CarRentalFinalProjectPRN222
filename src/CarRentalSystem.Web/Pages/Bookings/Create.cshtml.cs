using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Web.Pages.Bookings
{
    public class CreateModel : PageModel
    {
        private readonly ICarService _carService;
        private readonly IBookingService _bookingService;

        public CreateModel(ICarService carService, IBookingService bookingService)
        {
            _carService = carService;
            _bookingService = bookingService;
        }

        public CarDto? Car { get; set; }

        [BindProperty]
        public int CarId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Pickup date is required")]
        [DataType(DataType.Date)]
        public DateTime PickupDate { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Return date is required")]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Pickup location is required")]
        [StringLength(500)]
        public string PickupLocation { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Return location is required")]
        [StringLength(500)]
        public string ReturnLocation { get; set; } = string.Empty;

        [BindProperty]
        public string? DiscountCode { get; set; }

        [BindProperty]
        [StringLength(1000)]
        public string? SpecialRequests { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        public string PaymentMethod { get; set; } = "Cash";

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

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int carId, DateTime? pickupDate, DateTime? returnDate, string? pickupLocation, string? returnLocation)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            Car = await _carService.GetCarByIdAsync(carId);
            if (Car == null)
            {
                return NotFound();
            }

            if (!Car.IsAvailable)
            {
                ErrorMessage = "Xe này hiện không khả dụng để đặt.";
            }

            CarId = carId;
            
            // Use dates from query string if provided, otherwise default
            PickupDate = pickupDate ?? DateTime.Now.Date.AddDays(1);
            ReturnDate = returnDate ?? DateTime.Now.Date.AddDays(2);
            
            // Use locations from query string if provided
            PickupLocation = pickupLocation ?? Car.Location ?? string.Empty;
            ReturnLocation = returnLocation ?? Car.Location ?? string.Empty;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            Car = await _carService.GetCarByIdAsync(CarId);
            if (Car == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Validate dates
            if (PickupDate < DateTime.Now.Date)
            {
                ErrorMessage = "Pickup date cannot be in the past";
                return Page();
            }

            if (ReturnDate <= PickupDate)
            {
                ErrorMessage = "Return date must be after pickup date";
                return Page();
            }

            // Check availability
            var isAvailable = await _carService.IsCarAvailableAsync(CarId, PickupDate, ReturnDate);
            if (!isAvailable)
            {
                ErrorMessage = "Car is not available for the selected dates";
                return Page();
            }

            try
            {
                var createBookingDto = new CreateBookingDto
                {
                    UserId = int.Parse(userId),
                    CarId = CarId,
                    PickupDate = PickupDate,
                    ReturnDate = ReturnDate,
                    PickupLocation = PickupLocation,
                    ReturnLocation = ReturnLocation,
                    DiscountCode = DiscountCode,
                    SpecialRequests = SpecialRequests,
                    CustomerName = CustomerName,
                    CustomerPhone = CustomerPhone,
                    CustomerEmail = CustomerEmail,
                    PaymentMethod = PaymentMethod
                };

                var booking = await _bookingService.CreateBookingAsync(createBookingDto);

                if (booking == null)
                {
                    ErrorMessage = "Failed to create booking";
                    return Page();
                }

                TempData["SuccessMessage"] = "Booking created successfully!";
                return RedirectToPage("/Bookings/MyBookings");
            }
            catch (Exception)
            {
                ErrorMessage = "An error occurred while creating the booking";
                return Page();
            }
        }
    }
}
