using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Models
{
    // A book written by a student, offered for sale once a librarian approves it
    public class Publication
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Removed = "Removed";

        public int PublicationId { get; set; }
        [MaxLength(256)] public string AuthorUsername { get; set; } = string.Empty;
        [MaxLength(150)] public string Title { get; set; } = string.Empty;
        [MaxLength(1000)] public string Description { get; set; } = string.Empty;
        [Precision(10, 2)] public decimal Price { get; set; }
        public string CoverImageUrl { get; set; } = string.Empty;
        public string PdfFileName { get; set; } = string.Empty;
        [MaxLength(16)] public string Status { get; set; } = Pending;
        [MaxLength(500)] public string? RejectionReason { get; set; }
        public DateTime SubmittedAt { get; set; }
        [MaxLength(256)] public string? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}
