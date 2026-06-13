using System.ComponentModel.DataAnnotations;

namespace BloodWebsite.DTOs
{
    public class LoginRequestDto
    {
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
