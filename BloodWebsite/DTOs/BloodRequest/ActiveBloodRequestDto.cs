namespace BloodWebsite.DTOs.BloodRequest
{
    public class ActiveBloodRequestDto
    {
        public int RequestId { get; set; }

        public string RequesterName { get; set; } = string.Empty;

        public string BloodGroupNeeded { get; set; } = string.Empty;

        public string? HospitalName { get; set; }

        public int UnitsRequired { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
