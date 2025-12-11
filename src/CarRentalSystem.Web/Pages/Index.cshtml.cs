using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public IndexModel(ILogger<IndexModel> logger, IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    public List<Car> AvailableCars { get; set; } = new();

    public async Task OnGetAsync()
    {
        var allCars = await _unitOfWork.Cars.GetAvailableCarsAsync();
        AvailableCars = allCars.OrderByDescending(c => c.CreatedAt).ToList();
    }
}
