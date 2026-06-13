namespace BloodWebsite.DTOs.BloodRequest
{
    public class MyRequestResponseDto
    {
        public int RequestId { get; set; }

        public string BloodGroupNeeded { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? HospitalName { get; set; }

        public int UnitsRequired { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? PrimaryDonorName { get; set; }
    }
}
