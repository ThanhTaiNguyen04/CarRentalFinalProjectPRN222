using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OwnerEntity = CarRentalSystem.Data.Entities.Owner;

namespace CarRentalSystem.Web.Pages.Owner
{
    public class DashboardModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public OwnerEntity? OwnerInfo { get; set; }
        public int TotalCars { get; set; }
        public int ActiveBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<Car> MyCars { get; set; } = new();
        public List<Booking> RecentBookings { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (userIdStr == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            var userId = int.Parse(userIdStr);
            
            // Lấy thông tin owner
            var allOwners = await _unitOfWork.Owners.GetAllAsync();
            OwnerInfo = allOwners.FirstOrDefault(o => o.OwnerId == userId && o.IsVerified);

            if (OwnerInfo == null)
            {
                TempData["ErrorMessage"] = "Bạn chưa được xác minh là chủ xe hoặc đang chờ duyệt";
                return RedirectToPage("/Index");
            }

            await LoadDashboardDataAsync(OwnerInfo.OwnerId);
            return Page();
        }

        private async Task LoadDashboardDataAsync(int ownerId)
        {
            // Lấy danh sách xe
            var allCars = await _unitOfWork.Cars.GetAllAsync();
            MyCars = allCars
                .Where(c => c.OwnerId == ownerId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            TotalCars = MyCars.Count;

            // Lấy đơn thuê
            var allBookingsEnum = await _unitOfWork.Bookings.GetAllAsync();
            var allBookings = allBookingsEnum
                .Where(b => MyCars.Select(c => c.CarId).Contains(b.CarId))
                .ToList();

            RecentBookings = allBookings
                .OrderByDescending(b => b.CreatedAt)
                .Take(10)
                .ToList();

            // Đếm đơn đang hoạt động (Confirmed hoặc đang thuê)
            ActiveBookings = allBookings
                .Count(b => b.Status == "Confirmed" || b.Status == "Renting");

            // Tính doanh thu
            TotalRevenue = allBookings
                .Where(b => b.Status == "Completed" || b.Status == "Confirmed")
                .Sum(b => b.TotalCost);

            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            MonthlyRevenue = allBookings
                .Where(b => (b.Status == "Completed" || b.Status == "Confirmed") 
                    && b.CreatedAt.Month == currentMonth 
                    && b.CreatedAt.Year == currentYear)
                .Sum(b => b.TotalCost);
        }
    }
}
