using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodWebsite.Models
{
    [Table("BloodRequests")]
    public class BloodRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RequestedByUserId { get; set; }

        [Required]
        [StringLength(5)]
        public string BloodGroupNeeded { get; set; } = string.Empty;

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        [StringLength(200)]
        public string? HospitalName { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        public int UnitsRequired { get; set; } = 1;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public int? PrimaryDonorId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiresAt { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(RequestedByUserId))]
        [InverseProperty("RequestedBloods")]
        public Register? RequestedByUser { get; set; }

        [ForeignKey(nameof(PrimaryDonorId))]
        [InverseProperty("AcceptedBloodRequests")]
        public Register? PrimaryDonor { get; set; }

        public ICollection<RequestParticipant>? Participants { get; set; }

        public ICollection<RequestStatusHistory>? StatusHistories { get; set; }
    }
}