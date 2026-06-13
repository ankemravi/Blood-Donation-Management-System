using BloodWebsite.Models;

public class RequestParticipant
{
    public int Id { get; set; }

    public int RequestId { get; set; }
    public BloodRequest BloodRequest { get; set; }

    public int DonorUserId { get; set; }
    public Register Donor { get; set; }

    public string Role { get; set; } // Primary / Backup

    public string Status { get; set; } // Accepted / Rejected

    public decimal DistanceKm { get; set; }

    public DateTime AcceptedAt { get; set; }
}