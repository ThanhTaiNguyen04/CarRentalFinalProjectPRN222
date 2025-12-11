using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using OwnerEntity = CarRentalSystem.Data.Entities.Owner;

namespace CarRentalSystem.Web.Pages
{
    public class BecomeOwnerModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;

        public BecomeOwnerModel(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
        }

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public string Address { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập số CMND/CCCD")]
        public string IdentityCard { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Vui lòng nhập số GPLX")]
        public string DrivingLicense { get; set; } = string.Empty;

        [TempData]
        public string? ErrorMessage { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Kiểm tra đã đăng nhập chưa
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để trở thành chủ xe";
                return RedirectToPage("/Auth/Login");
            }

            var userId = int.Parse(userIdString);

            // Kiểm tra đã là Owner chưa
            var allOwners = await _unitOfWork.Owners.GetAllAsync();
            var existingOwner = allOwners.FirstOrDefault(o => o.OwnerId == userId);

            if (existingOwner != null)
            {
                if (existingOwner.IsVerified)
                {
                    TempData["ErrorMessage"] = "Bạn đã là chủ xe của hệ thống";
                    return RedirectToPage("/Owner/Dashboard");
                }
                else
                {
                    TempData["ErrorMessage"] = "Đơn đăng ký của bạn đang chờ xét duyệt";
                    return RedirectToPage("/Index");
                }
            }

            // Lấy thông tin user để điền sẵn
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user != null)
            {
                FullName = user.FullName ?? string.Empty;
                PhoneNumber = user.PhoneNumber ?? string.Empty;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString))
            {
                ErrorMessage = "Vui lòng đăng nhập để tiếp tục";
                return RedirectToPage("/Auth/Login");
            }

            var userId = int.Parse(userIdString);

            try
            {
                // Get user info
                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                
                // Tạo Owner mới (no image uploads - only document numbers)
                var owner = new OwnerEntity
                {
                    OwnerId = userId,
                    FullName = FullName,
                    Email = user?.Email ?? string.Empty,
                    PhoneNumber = PhoneNumber,
                    Address = Address,
                    IdentityCard = IdentityCard,
                    DrivingLicense = DrivingLicense,
                    Rating = 0,
                    TotalTrips = 0,
                    IsVerified = false, // Chờ Admin duyệt
                    CreatedAt = DateTime.Now
                };

                await _unitOfWork.Owners.AddAsync(owner);
                await _unitOfWork.SaveChangesAsync();

                SuccessMessage = "Đăng ký thành công! Chúng tôi sẽ xét duyệt trong vòng 1-2 ngày làm việc.";
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
                return Page();
            }
        }

        private async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
            {
                throw new Exception("File không hợp lệ");
            }

            // Kiểm tra dung lượng file (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
            {
                throw new Exception("Kích thước file không được vượt quá 5MB");
            }

            // Kiểm tra định dạng file
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                throw new Exception("Chỉ chấp nhận file ảnh JPG, JPEG, PNG");
            }

            // Tạo tên file unique
            var fileName = $"{folder}_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{extension}";
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);

            // Tạo thư mục nếu chưa tồn tại
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, fileName);

            // Lưu file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Trả về đường dẫn tương đối
            return $"/uploads/{folder}/{fileName}";
        }
    }
}
