using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Models
{
    // One purchase of a student publication, paid manually and confirmed by Admin
    public class PublicationSale
    {
        public const string Pending = "Pending";
        public const string Paid = "Paid";
        public const string Rejected = "Rejected";

        public int PublicationSaleId { get; set; }
        public int PublicationId { get; set; }
        public Publication Publication { get; set; } = null!;
        [MaxLength(256)] public string BuyerUsername { get; set; } = string.Empty;

        // copied at purchase time, so later changes don't alter old sales
        [Precision(10, 2)] public decimal Amount { get; set; }
        [Precision(5, 2)] public decimal CommissionPercent { get; set; }
        [Precision(10, 2)] public decimal CommissionAmount { get; set; }
        [Precision(10, 2)] public decimal AuthorAmount { get; set; }

        [MaxLength(8)] public string PaymentMethod { get; set; } = string.Empty;
        [MaxLength(50)] public string? PaymentReference { get; set; }
        [MaxLength(16)] public string Status { get; set; } = Pending;
        public DateTime RequestedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime? SettledAt { get; set; } // when Admin paid the author
    }
}
