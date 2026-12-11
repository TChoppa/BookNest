using System.ComponentModel.DataAnnotations;

namespace BookNest.DTO
{
    public class PublicationSubmitDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required.")]
        [Range(1, 100000, ErrorMessage = "Price must be between ₹1 and ₹1,00,000.")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage = "Cover image is required.")]
        [Display(Name = "Cover image (JPG or PNG, up to 2 MB)")]
        public IFormFile? Cover { get; set; }

        [Required(ErrorMessage = "Book PDF is required.")]
        [Display(Name = "Book file (PDF, up to 20 MB)")]
        public IFormFile? Pdf { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Please confirm this is your own work.")]
        public bool OwnWork { get; set; }
    }
}
