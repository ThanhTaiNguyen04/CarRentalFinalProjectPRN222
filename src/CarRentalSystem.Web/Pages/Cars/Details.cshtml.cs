using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages.Cars
{
    public class DetailsModel : PageModel
    {
        private readonly ICarService _carService;
        private readonly IReviewService _reviewService;

        public DetailsModel(ICarService carService, IReviewService reviewService)
        {
            _carService = carService;
            _reviewService = reviewService;
        }

        public CarDto? Car { get; set; }
        public List<ReviewDto> Reviews { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Car = await _carService.GetCarByIdAsync(id);
            
            if (Car == null)
            {
                return NotFound();
            }

            Reviews = (await _reviewService.GetReviewsByCarIdAsync(id)).ToList();
            
            return Page();
        }
    }
}
