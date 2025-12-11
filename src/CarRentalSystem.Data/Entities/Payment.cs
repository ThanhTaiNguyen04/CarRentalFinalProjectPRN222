using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.Data.Entities
{
    [Table("Payments")]
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = string.Empty; // CreditCard, BankTransfer, Cash, EWallet

        [Required]
        [MaxLength(50)]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Processing, Completed, Failed

        [MaxLength(100)]
        public string? TransactionId { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [MaxLength(500)]
        public string? PaymentNotes { get; set; }

        // Commission tracking
        [Column(TypeName = "decimal(5,2)")]
        public decimal? CommissionRate { get; set; } = 15.0M;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CommissionAmount { get; set; } = 0M;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OwnerAmount { get; set; } = 0M;

        public bool IsOwnerPaid { get; set; } = false;

        public DateTime? OwnerPaidAt { get; set; }

        [MaxLength(500)]
        public string? OwnerPaymentNote { get; set; }

        // Navigation properties
        [ForeignKey(nameof(BookingId))]
        public virtual Booking Booking { get; set; } = null!;
    }
}
