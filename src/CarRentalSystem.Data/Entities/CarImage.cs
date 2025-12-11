using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.Data.Entities
{
    [Table("CarImages")]
    public class CarImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        public int CarId { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsPrimary { get; set; } = false;

        public int DisplayOrder { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey(nameof(CarId))]
        public virtual Car Car { get; set; } = null!;
    }
}
