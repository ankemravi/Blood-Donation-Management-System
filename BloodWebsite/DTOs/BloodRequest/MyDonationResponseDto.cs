namespace BloodWebsite.DTOs.BloodRequest
{
    public class MyDonationResponseDto
    {
        public int RequestId { get; set; }

        public string RequesterName { get; set; } = string.Empty;

        public string BloodGroupNeeded { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? HospitalName { get; set; }

        public DateTime AcceptedAt { get; set; }
    }
}
