using System;

namespace CarRentalSystem.Services.DTOs
{
    public class CarImageDto
    {
        public int ImageId { get; set; }
        public int CarId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class CreateCarImageDto
    {
        public int CarId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
    }
}
