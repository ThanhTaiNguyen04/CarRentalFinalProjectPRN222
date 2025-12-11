using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OwnerEntity = CarRentalSystem.Data.Entities.Owner;

namespace CarRentalSystem.Web.Pages
{
    public class DebugCarsModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;

        public DebugCarsModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<Car> AllCars { get; set; } = new();
        public List<OwnerEntity> AllOwners { get; set; } = new();

        public async Task OnGetAsync()
        {
            AllCars = (await _unitOfWork.Cars.GetAllAsync()).ToList();
            AllOwners = (await _unitOfWork.Owners.GetAllOwnersAsync()).ToList();
        }
    }
}
