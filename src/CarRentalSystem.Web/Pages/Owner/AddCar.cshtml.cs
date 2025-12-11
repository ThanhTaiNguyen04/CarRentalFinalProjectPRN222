using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using OwnerEntity = CarRentalSystem.Data.Entities.Owner;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Owner
{
    public class AddCarModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;

        public AddCarModel(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
        }

        // Step 1: Thông tin xe
        [BindProperty]
        public string LicensePlate { get; set; } = string.Empty;

        [BindProperty]
        public string Brand { get; set; } = string.Empty;

        [BindProperty]
        public string Model { get; set; } = string.Empty;

        [BindProperty]
        public int SeatingCapacity { get; set; }

        [BindProperty]
        public int Year { get; set; }

        [BindProperty]
        public string TransmissionType { get; set; } = string.Empty;

        [BindProperty]
        public string FuelType { get; set; } = string.Empty;

        [BindProperty]
        public decimal Mileage { get; set; }

        [BindProperty]
        public string? Description { get; set; }

        [BindProperty]
        public List<string> Features { get; set; } = new();

        // Step 2: Cho thuê
        [BindProperty]
        public decimal DailyRate { get; set; }

        [BindProperty]
        public int WeeklyDiscount { get; set; }

        [BindProperty]
        public bool AutoAccept { get; set; }

        [BindProperty]
        public string Location { get; set; } = string.Empty;

        // Step 3: Hình ảnh
        [BindProperty]
        public IFormFile? Image1 { get; set; }

        [BindProperty]
        public IFormFile? Image2 { get; set; }

        [BindProperty]
        public IFormFile? Image3 { get; set; }

        // Error properties
        public string? LicensePlateError { get; set; }
        public string? BasicInfoError { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (userIdStr == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đăng ký xe";
                return RedirectToPage("/Auth/Login");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine("=== OnPostAsync CALLED ===");
            Console.WriteLine($"LicensePlate: {LicensePlate}");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            
            var userIdStr = HttpContext.Session.GetString("UserId");
            Console.WriteLine($"UserId from session: {userIdStr}");
            
            if (string.IsNullOrEmpty(userIdStr))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để tiếp tục";
                return RedirectToPage("/Auth/Login");
            }

            var userId = int.Parse(userIdStr);

            try
            {
                Console.WriteLine("Starting car creation...");
                // Lấy thông tin user hiện tại
                var allUsers = await _unitOfWork.Users.GetAllAsync();
                var user = allUsers.FirstOrDefault(u => u.UserId == userId);
                
                if (user == null)
                {
                    ErrorMessage = "Không tìm thấy thông tin người dùng";
                    return Page();
                }

                // Tìm hoặc tạo Owner record dựa trên email/phone
                var allOwners = await _unitOfWork.Owners.GetAllOwnersAsync();
                var owner = allOwners.FirstOrDefault(o => o.Email == user.Email || o.PhoneNumber == user.PhoneNumber);

                if (owner == null)
                {
                    // Tự động tạo Owner record khi user đăng xe lần đầu
                    owner = new OwnerEntity
                    {
                        FullName = user.FullName,
                        PhoneNumber = user.PhoneNumber,
                        Email = user.Email,
                        IdentityCard = "Chưa cập nhật",
                        DrivingLicense = "Chưa cập nhật",
                        Rating = 0,
                        TotalTrips = 0,
                        IsVerified = true, // Tự động duyệt
                        CreatedAt = DateTime.Now
                    };

                    await _unitOfWork.Owners.AddAsync(owner);
                    await _unitOfWork.SaveChangesAsync();
                }

                // Tạo xe mới
                var car = new Car
                {
                    OwnerId = owner.OwnerId,
                    CategoryId = 1,
                    Brand = Brand,
                    Model = Model,
                    Year = Year,
                    LicensePlate = LicensePlate,
                    Color = "Không xác định", // Không có trong form mới
                    SeatingCapacity = SeatingCapacity,
                    TransmissionType = TransmissionType,
                    FuelType = FuelType,
                    Mileage = Mileage,
                    DailyRate = DailyRate * 1000, // Convert K to VND
                    Location = Location,
                    Description = Description ?? string.Empty,
                    Features = Features != null && Features.Any() ? string.Join(", ", Features) : string.Empty,
                    Status = "Pending", // Chờ admin duyệt
                    CreatedAt = DateTime.Now
                };

                await _unitOfWork.Cars.AddAsync(car);
                await _unitOfWork.SaveChangesAsync();
                
                Console.WriteLine($"Car created with ID: {car.CarId}, Status: {car.Status}");

                // Lưu ảnh
                var images = new[] { Image1, Image2, Image3 };
                for (int i = 0; i < images.Length; i++)
                {
                    if (images[i] != null)
                    {
                        var imagePath = await SaveImageAsync(images[i], "cars");
                        if (imagePath != null)
                        {
                            var carImage = new CarImage
                            {
                                CarId = car.CarId,
                                ImageUrl = imagePath,
                                IsPrimary = (i == 0)
                            };
                            await _unitOfWork.CarImages.AddAsync(carImage);
                        }
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                
                Console.WriteLine($"SUCCESS! Car {car.CarId} saved with {car.CarImages?.Count ?? 0} images");

                TempData["SuccessMessage"] = $"✅ Đăng ký xe thành công!|Xe {car.Brand} {car.Model} ({car.LicensePlate}) đã được nộp đơn. Staff sẽ duyệt trong vòng 1-2 ngày làm việc.";
                return RedirectToPage("/Owner/MyCars");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in AddCar: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToPage();
            }
        }

        private async Task<string?> SaveImageAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                return null;

            if (file.Length > 5 * 1024 * 1024)
            {
                ErrorMessage = "Kích thước ảnh không được vượt quá 5MB";
                return null;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                ErrorMessage = "Chỉ chấp nhận file JPG, JPEG, PNG";
                return null;
            }

            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8);
            var fileName = $"{folder}_{timestamp}_{uniqueId}{extension}";

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{folder}/{fileName}";
        }
    }
}
