using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Staff
{
    public class CarRequestsModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;

        public CarRequestsModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<Car> PendingCars { get; set; } = new();
        public List<Car> ApprovedCars { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Staff" && role != "Admin")
            {
                return RedirectToPage("/AccessDenied");
            }

            await LoadCarsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(int carId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Staff" && role != "Admin")
            {
                return RedirectToPage("/AccessDenied");
            }

            try
            {
                var car = await _unitOfWork.Cars.GetByIdAsync(carId);
                if (car == null)
                {
                    ErrorMessage = "Không tìm thấy xe";
                    return RedirectToPage();
                }

                car.Status = "Available";
                _unitOfWork.Cars.Update(car);
                await _unitOfWork.SaveChangesAsync();

                SuccessMessage = $"Đã duyệt xe {car.Brand} {car.Model} - {car.LicensePlate} thành công";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(int carId, string? rejectReason)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Staff" && role != "Admin")
            {
                return RedirectToPage("/AccessDenied");
            }

            try
            {
                var car = await _unitOfWork.Cars.GetByIdAsync(carId);
                if (car == null)
                {
                    ErrorMessage = "Không tìm thấy xe";
                    return RedirectToPage();
                }

                var allCarImages = await _unitOfWork.CarImages.GetAllAsync();
                var carImages = allCarImages.Where(ci => ci.CarId == carId).ToList();
                foreach (var image in carImages)
                {
                    _unitOfWork.CarImages.Delete(image);
                }

                _unitOfWork.Cars.Delete(car);
                await _unitOfWork.SaveChangesAsync();

                SuccessMessage = $"Đã từ chối và xóa xe {car.Brand} {car.Model}";
                if (!string.IsNullOrEmpty(rejectReason))
                {
                    // TODO: Send notification to owner with reject reason
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToPage();
        }

        private async Task LoadCarsAsync()
        {
            var allCars = (await _unitOfWork.Cars.GetAllAsync())
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            PendingCars = allCars.Where(c => c.Status == "Pending").ToList();
            ApprovedCars = allCars.Where(c => c.Status == "Available").ToList();
        }
    }
}
