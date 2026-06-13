namespace BloodWebsite.DTOs.BloodRequest
{
    public class BloodRequestDetailsDto
    {
        public int RequestId { get; set; }

        public string RequesterName { get; set; } = string.Empty;

        public string RequesterPhone { get; set; } = string.Empty;

        public string BloodGroupNeeded { get; set; } = string.Empty;

        public string? HospitalName { get; set; }

        public int UnitsRequired { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? PrimaryDonorName { get; set; }

        public string? PrimaryDonorPhone { get; set; }
    }
}
