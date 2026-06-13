namespace BloodWebsite.DTOs
{
    public class NearbyDonorDto
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string BloodGroup { get; set; } = string.Empty;

        public decimal DistanceKm { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;
    }
}
