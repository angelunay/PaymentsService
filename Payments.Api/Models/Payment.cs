using System;
using System.ComponentModel.DataAnnotations;

namespace Payments.Api.Models
{
    public class Payment
    {
        [Key]
        public Guid PaymentId { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string ReferenceId { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = string.Empty;

        [Required]
        public PaymentStatus Status { get; set; }

        [MaxLength(250)]
        public string? RejectionReason { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }
    }
}
