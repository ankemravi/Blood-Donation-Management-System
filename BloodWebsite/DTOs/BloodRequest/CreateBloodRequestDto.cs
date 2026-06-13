using System.ComponentModel.DataAnnotations;

namespace BloodWebsite.DTOs.BloodRequest
{
    public class CreateBloodRequestDto
    {
        private static readonly string[] ValidBloodGroups =
            { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

        [Required]
        public string BloodGroupNeeded { get; set; } = string.Empty;

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        public string? HospitalName { get; set; }

        public string? City { get; set; }

        public int UnitsRequired { get; set; } = 1;

        public string? Description { get; set; }

        public bool IsValidBloodGroup() =>
            ValidBloodGroups.Contains(BloodGroupNeeded);
    }
}