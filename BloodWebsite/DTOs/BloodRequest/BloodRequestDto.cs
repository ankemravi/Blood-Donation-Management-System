namespace BloodWebsite.DTOs.BloodRequest
{
    public class BloodRequestDto
    {
        public int RequestId { get; set; }
        public string BloodGroupNeeded { get; set; }
        public string HospitalName { get; set; }
        public string City { get; set; }
        public int UnitsRequired { get; set; }
        public string Status { get; set; }
        public double DistanceKm { get; set; }
       
    }
}
