using System.ComponentModel.DataAnnotations;

namespace BookNest.DTO
{
    public class RegisterDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 20 characters.")]
        [RegularExpression("^[A-Za-z0-9]+$", ErrorMessage = "Username can contain only letters and numbers.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "First name must be between 3 and 20 characters.")]
        [RegularExpression("^[A-Za-z0-9]+$", ErrorMessage = "First name can contain only letters and numbers.")]
        public string Firstname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Last name must be between 3 and 20 characters.")]
        [RegularExpression("^[A-Za-z0-9]+$", ErrorMessage = "Last name can contain only letters and numbers.")]
        public string Lastname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254, ErrorMessage = "Email address cannot exceed 254 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
        public string Password { get; set; } = string.Empty;

        [Range(1, 2, ErrorMessage = "You can register only as Student or Faculty.")]
        public int Fk_RoleId { get; set; }
    }
}
