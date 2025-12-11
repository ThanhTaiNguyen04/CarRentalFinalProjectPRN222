using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OwnerEntity = CarRentalSystem.Data.Entities.Owner;

namespace CarRentalSystem.Web.Pages.Owner
{
    public class MyCarsModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;

        public MyCarsModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<Car> MyCars { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (userIdStr == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            var userId = int.Parse(userIdStr);
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            var allOwners = await _unitOfWork.Owners.GetAllOwnersAsync();
            var owner = allOwners.FirstOrDefault(o => o.Email == user.Email || o.PhoneNumber == user.PhoneNumber);

            if (owner == null)
            {
                // User chưa có xe nào
                MyCars = new List<Car>();
                return Page();
            }

            await LoadCarsAsync(owner.OwnerId);
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int carId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userId.Value);
            if (user == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            var allOwners = await _unitOfWork.Owners.GetAllOwnersAsync();
            var owner = allOwners.FirstOrDefault(o => o.Email == user.Email || o.PhoneNumber == user.PhoneNumber);

            if (owner == null)
            {
                ErrorMessage = "Bạn không phải là chủ xe";
                return RedirectToPage();
            }

            try
            {
                var car = await _unitOfWork.Cars.GetByIdAsync(carId);
                if (car == null || car.OwnerId != owner.OwnerId)
                {
                    ErrorMessage = "Không tìm thấy xe hoặc xe không thuộc về bạn";
                    return RedirectToPage();
                }
                
                var allBookings = await _unitOfWork.Bookings.GetAllAsync();

                // Check active bookings
                var hasActiveBookings = allBookings.Any(b => 
                    b.CarId == carId && (b.Status == "Confirmed" || b.Status == "Renting" || b.Status == "Pending"));

                if (hasActiveBookings)
                {
                    ErrorMessage = "Không thể xóa xe đang có đơn thuê đang hoạt động";
                    return RedirectToPage();
                }

                // Delete car images first
                var allCarImages = await _unitOfWork.CarImages.GetAllAsync();
                var carImages = allCarImages.Where(ci => ci.CarId == carId).ToList();
                foreach (var image in carImages)
                {
                    _unitOfWork.CarImages.Delete(image);
                }

                // Delete car
                _unitOfWork.Cars.Delete(car);
                await _unitOfWork.SaveChangesAsync();

                SuccessMessage = $"Đã xóa xe {car.Brand} {car.Model} thành công";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToPage();
        }

        private async Task LoadCarsAsync(int ownerId)
        {
            var allCars = await _unitOfWork.Cars.GetAllAsync();
            MyCars = allCars
                .Where(c => c.OwnerId == ownerId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }
    }
}
