using System;

namespace CarRentalSystem.Services.DTOs
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? PaymentNotes { get; set; }
    }

    public class CreatePaymentDto
    {
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string? PaymentNotes { get; set; }
    }

    public class ProcessPaymentDto
    {
        public int BookingId { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string? TransactionId { get; set; }
        public string? PaymentNotes { get; set; }
    }
}
