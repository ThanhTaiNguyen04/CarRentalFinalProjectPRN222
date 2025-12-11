using System;

namespace CarRentalSystem.Services.DTOs
{
    public class MaintenanceRecordDto
    {
        public int MaintenanceId { get; set; }
        public int CarId { get; set; }
        public string CarInfo { get; set; } = string.Empty;
        public string MaintenanceType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public decimal Cost { get; set; }
        public string? PerformedBy { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateMaintenanceRecordDto
    {
        public int CarId { get; set; }
        public string MaintenanceType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public decimal Cost { get; set; }
        public string? PerformedBy { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
    }
}
