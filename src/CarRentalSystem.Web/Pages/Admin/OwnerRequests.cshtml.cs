using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OwnerEntity = CarRentalSystem.Data.Entities.Owner;

namespace CarRentalSystem.Web.Pages.Admin
{
    public class OwnerRequestsModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;

        public OwnerRequestsModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<OwnerEntity> PendingOwners { get; set; } = new();
        public List<OwnerEntity> ApprovedOwners { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToPage("/AccessDenied");
            }

            await LoadOwnersAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(int ownerId)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToPage("/AccessDenied");
            }

            try
            {
                var owner = await _unitOfWork.Owners.GetByIdAsync(ownerId);
                if (owner == null)
                {
                    ErrorMessage = "Không tìm thấy chủ xe";
                    return RedirectToPage();
                }

                owner.IsVerified = true;
                _unitOfWork.Owners.Update(owner);
                await _unitOfWork.SaveChangesAsync();

                SuccessMessage = $"Đã duyệt chủ xe {owner.FullName} thành công";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(int ownerId, string? rejectReason)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToPage("/AccessDenied");
            }

            try
            {
                var owner = await _unitOfWork.Owners.GetByIdAsync(ownerId);
                if (owner == null)
                {
                    ErrorMessage = "Không tìm thấy chủ xe";
                    return RedirectToPage();
                }

                _unitOfWork.Owners.Delete(owner);
                await _unitOfWork.SaveChangesAsync();

                SuccessMessage = $"Đã từ chối đơn đăng ký của {owner.FullName}";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToPage();
        }

        private async Task LoadOwnersAsync()
        {
            var allOwners = (await _unitOfWork.Owners.GetAllAsync()).ToList();
            PendingOwners = allOwners.Where(o => !o.IsVerified).OrderByDescending(o => o.CreatedAt).ToList();
            ApprovedOwners = allOwners.Where(o => o.IsVerified).OrderByDescending(o => o.CreatedAt).ToList();
        }
    }
}
