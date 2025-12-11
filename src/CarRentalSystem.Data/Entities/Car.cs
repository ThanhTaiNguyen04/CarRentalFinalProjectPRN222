using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.Data.Entities
{
    [Table("Cars")]
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        [MaxLength(50)]
        public string? Color { get; set; }

        [Required]
        [MaxLength(20)]
        public string LicensePlate { get; set; } = string.Empty;

        public int SeatingCapacity { get; set; }

        [Required]
        [MaxLength(50)]
        public string TransmissionType { get; set; } = string.Empty; // Automatic, Manual

        [MaxLength(50)]
        public string? FuelType { get; set; } // Petrol, Diesel, Electric, Hybrid

        public decimal Mileage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DailyRate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Available"; // Available, Rented, Maintenance

        [MaxLength(1000)]
        public string? Features { get; set; } // JSON string: GPS, Bluetooth, etc.

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int? OwnerId { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey(nameof(CategoryId))]
        public virtual CarCategory Category { get; set; } = null!;

        [ForeignKey(nameof(OwnerId))]
        public virtual Owner? Owner { get; set; }

        public virtual ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    }
}
