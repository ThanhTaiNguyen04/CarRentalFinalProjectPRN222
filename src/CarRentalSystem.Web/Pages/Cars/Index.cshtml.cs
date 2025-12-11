using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarRentalSystem.Web.Pages.Cars
{
    public class IndexModel : PageModel
    {
        private readonly ICarService _carService;
        private readonly ICarCategoryService _categoryService;

        public IndexModel(ICarService carService, ICarCategoryService categoryService)
        {
            _carService = carService;
            _categoryService = categoryService;
        }

        public List<CarListDto> Cars { get; set; } = new();
        public SelectList Categories { get; set; } = new SelectList(new List<SelectListItem>());
        
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public decimal? MinPrice { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public decimal? MaxPrice { get; set; }

        public async Task OnGetAsync()
        {
            // Load categories for filter
            var categories = await _categoryService.GetAllCategoriesAsync();
            Categories = new SelectList(categories, "CategoryId", "CategoryName", CategoryId);

            // Load cars based on filters
            if (!string.IsNullOrEmpty(SearchTerm) || CategoryId.HasValue || MinPrice.HasValue || MaxPrice.HasValue)
            {
                var allCars = await _carService.GetAllCarsAsync();
                Cars = allCars.Where(c =>
                    (string.IsNullOrEmpty(SearchTerm) || c.Brand.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) || c.Model.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)) &&
                    (!CategoryId.HasValue || c.CategoryId == CategoryId.Value) &&
                    (!MinPrice.HasValue || c.DailyRate >= MinPrice.Value) &&
                    (!MaxPrice.HasValue || c.DailyRate <= MaxPrice.Value)
                ).ToList();
            }
            else
            {
                Cars = (await _carService.GetAllCarsAsync()).ToList();
            }
        }
    }
}
