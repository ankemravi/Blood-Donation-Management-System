using System.ComponentModel.DataAnnotations;

namespace BloodWebsite.DTOs
{
    public class RegisterRequestDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        [Required]
        public string Password { get; set; } = string.Empty;

        public string? BloodGroup { get; set; }

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        [Required]
        public string City { get; set; } = string.Empty;
    }
}
