namespace CarRentalSystem.Services.DTOs
{
    public class CarCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CarCount { get; set; }
    }

    public class CreateCarCategoryDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
