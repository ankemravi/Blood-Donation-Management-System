using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodWebsite.Models
{
    [Table("Register")]
    public class Register
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(5)]
        public string? BloodGroup { get; set; }

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        public bool IsAvailableDonor { get; set; } = true;

        public DateTime? LastDonatedAt { get; set; }


        public DateTime CreatedAt { get; set; }

        // Navigation Properties

        [InverseProperty("RequestedByUser")]
        public ICollection<BloodRequest>? RequestedBloods { get; set; }

        [InverseProperty("PrimaryDonor")]
        public ICollection<BloodRequest>? AcceptedBloodRequests { get; set; }

        public ICollection<RequestParticipant>? Participations { get; set; }
    }
}
