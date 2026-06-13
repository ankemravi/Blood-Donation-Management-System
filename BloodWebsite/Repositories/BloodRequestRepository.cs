using BloodWebsite.Data;
using BloodWebsite.DTOs.BloodRequest;
using BloodWebsite.Models;
using BloodWebsite.Repositories.Interfaces;
using BloodWebsite.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BloodWebsite.Repositories
{
    public class BloodRequestRepository : IBloodRequestRepository
    {
        private readonly AppDbContext _context;

        public BloodRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BloodRequest> CreateRequestAsync(BloodRequest request)
        {
            await _context.BloodRequests.AddAsync(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<BloodRequest?> GetByIdAsync(int id)
        {
            return await _context.BloodRequests
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Register>> GetMatchingDonorsAsync(
            string bloodGroup, int requestUserId)
        {
            return await _context.Registers
                .Where(x =>
                    x.BloodGroup == bloodGroup &&
                    x.IsAvailableDonor == true &&
                    x.Id != requestUserId)
                .ToListAsync();
        }

        public async Task<bool> AcceptBloodRequestAsync(int requestId, int donorUserId)
        {
            var request = await _context.BloodRequests
                .FirstOrDefaultAsync(x => x.Id == requestId);

            if (request == null)
                return false;

            if (request.Status == "Completed" ||
                request.Status == "Expired")
                return false;

            if (request.RequestedByUserId == donorUserId)
                return false;

            var alreadyAccepted = await _context.RequestParticipants
                .AnyAsync(x =>
                    x.RequestId == requestId &&
                    x.DonorUserId == donorUserId);

            if (alreadyAccepted)
                return false;

            var donor = await _context.Registers
                .FirstOrDefaultAsync(x => x.Id == donorUserId);

            if (donor == null || !donor.IsAvailableDonor)
                return false;

            if (donor.LastDonatedAt != null &&
                donor.LastDonatedAt > DateTime.UtcNow.AddDays(-90))
                return false;

            double distanceKm = DistanceHelper.CalculateDistance(
                (double)request.Latitude,
                (double)request.Longitude,
                (double)donor.Latitude,
                (double)donor.Longitude);

            // Must be within 10km
            if (distanceKm > 10)
                return false;

            var participant = new RequestParticipant
            {
                RequestId = requestId,
                DonorUserId = donorUserId,
                Status = "Accepted",
                Role = "Backup",          // ← set default role before saving
                DistanceKm = (decimal)Math.Round(distanceKm, 2),
                AcceptedAt = DateTime.UtcNow
            };

            _context.RequestParticipants.Add(participant);
            await _context.SaveChangesAsync();

            // Re-sort all participants and reassign roles
            var participants = await _context.RequestParticipants
                .Where(x => x.RequestId == requestId)
                .OrderBy(x => x.DistanceKm)
                .ToListAsync();

            for (int i = 0; i < participants.Count; i++)
            {
                participants[i].Role = i == 0 ? "Primary" : "Backup";
            }

            request.PrimaryDonorId = participants[0].DonorUserId;
            request.Status = "Accepted";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CompleteBloodRequestAsync(int requestId, int userId)
        {
            var request = await _context.BloodRequests
                .FirstOrDefaultAsync(x => x.Id == requestId);

            if (request == null || request.Status != "Accepted")
                return false;

            // Only the requester can complete it
            if (request.RequestedByUserId != userId)
                return false;

            request.Status = "Completed";

            if (request.PrimaryDonorId != null)
            {
                var donor = await _context.Registers
                    .FirstOrDefaultAsync(x => x.Id == request.PrimaryDonorId);

                if (donor != null)
                {
                    donor.LastDonatedAt = DateTime.UtcNow;
                    donor.IsAvailableDonor = false;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<MyRequestResponseDto>> GetMyRequestsAsync(int userId)
        {
            return await _context.BloodRequests
                .Where(r => r.RequestedByUserId == userId)
                .Select(r => new MyRequestResponseDto
                {
                    RequestId = r.Id,
                    BloodGroupNeeded = r.BloodGroupNeeded,
                    Status = r.Status,
                    HospitalName = r.HospitalName,
                    UnitsRequired = r.UnitsRequired,
                    CreatedAt = r.CreatedAt,
                    PrimaryDonorName = r.PrimaryDonor != null
                        ? r.PrimaryDonor.FullName : null
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<MyDonationResponseDto>> GetMyDonationsAsync(int donorUserId)
        {
            return await _context.RequestParticipants
                .Where(r => r.DonorUserId == donorUserId)
                .Select(r => new MyDonationResponseDto
                {
                    RequestId = r.RequestId,
                    RequesterName = r.BloodRequest!.RequestedByUser!.FullName,
                    BloodGroupNeeded = r.BloodRequest.BloodGroupNeeded,
                    Status = r.BloodRequest.Status,
                    HospitalName = r.BloodRequest.HospitalName,
                    AcceptedAt = r.AcceptedAt
                })
                .OrderByDescending(r => r.AcceptedAt)
                .ToListAsync();
        }

        public async Task<List<ActiveBloodRequestDto>> GetActiveBloodRequestsAsync()
        {
            return await _context.BloodRequests
                .Where(r => r.Status == "Pending" || r.Status == "Accepted")
                .Select(r => new ActiveBloodRequestDto
                {
                    RequestId = r.Id,
                    RequesterName = r.RequestedByUser!.FullName,
                    BloodGroupNeeded = r.BloodGroupNeeded,
                    HospitalName = r.HospitalName,
                    UnitsRequired = r.UnitsRequired,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<BloodRequestDetailsDto?> GetRequestDetailsAsync(int requestId)
        {
            return await _context.BloodRequests
                .Where(r => r.Id == requestId)
                .Select(r => new BloodRequestDetailsDto
                {
                    RequestId = r.Id,
                    RequesterName = r.RequestedByUser!.FullName,
                    RequesterPhone = r.RequestedByUser.PhoneNumber,
                    BloodGroupNeeded = r.BloodGroupNeeded,
                    HospitalName = r.HospitalName,
                    UnitsRequired = r.UnitsRequired,
                    Status = r.Status,
                    Description = r.Description,
                    CreatedAt = r.CreatedAt,
                    PrimaryDonorName = r.PrimaryDonor != null
                        ? r.PrimaryDonor.FullName : null,
                    PrimaryDonorPhone = r.PrimaryDonor != null
                        ? r.PrimaryDonor.PhoneNumber : null
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<BloodRequestDto>> GetAvailableRequestsForDonorAsync(int donorUserId)
        {
            var donor = await _context.Registers
                .FirstOrDefaultAsync(x => x.Id == donorUserId);

            if (donor == null || donor.BloodGroup == null)
                return new List<BloodRequestDto>();

            // Get compatible blood groups for this donor
            var compatibleGroups = GetCompatibleBloodGroups(donor.BloodGroup);

            var requests = await _context.BloodRequests
    .Where(r =>
        (r.Status == "Pending" || r.Status == "Accepted") &&
        compatibleGroups.Contains(r.BloodGroupNeeded) &&
        r.RequestedByUserId != donorUserId &&
        !r.Participants!.Any(p => p.DonorUserId == donorUserId)) // ← already accepted check
    .ToListAsync();

            var result = new List<BloodRequestDto>();

            foreach (var r in requests)
            {
                double distance = DistanceHelper.CalculateDistance(
                    (double)donor.Latitude,
                    (double)donor.Longitude,
                    (double)r.Latitude,
                    (double)r.Longitude);

                if (distance <= 10)
                {
                    result.Add(new BloodRequestDto
                    {
                        RequestId = r.Id,
                        BloodGroupNeeded = r.BloodGroupNeeded,
                        HospitalName = r.HospitalName,
                        City = r.City ?? string.Empty,
                        UnitsRequired = r.UnitsRequired,
                        Status = r.Status,
                        DistanceKm = Math.Round(distance, 2)
                    });
                }
            }

            return result.OrderBy(x => x.DistanceKm).ToList();
        }

        // Background job: expire pending requests older than 6 hours
        public async Task ExpireOldRequestsAsync()
        {
            var expiredRequests = await _context.BloodRequests
                .Where(r =>
                    r.Status == "Pending" &&
                    r.ExpiresAt != null &&
                    r.ExpiresAt < DateTime.UtcNow)
                .ToListAsync();

            foreach (var request in expiredRequests)
            {
                request.Status = "Expired";
            }

            if (expiredRequests.Any())
                await _context.SaveChangesAsync();
        }

        // Background job: reset donor availability after 90 days
        public async Task ResetDonorAvailabilityAsync()
        {
            var cutoff = DateTime.UtcNow.AddDays(-90);

            var donors = await _context.Registers
                .Where(d =>
                    d.IsAvailableDonor == false &&
                    d.LastDonatedAt != null &&
                    d.LastDonatedAt <= cutoff)
                .ToListAsync();

            foreach (var donor in donors)
            {
                donor.IsAvailableDonor = true;
            }

            if (donors.Any())
                await _context.SaveChangesAsync();
        }
        public async Task<bool> CancelRequestAsync(int requestId, int userId)
        {
            var request = await _context.BloodRequests
                .FirstOrDefaultAsync(x => x.Id == requestId);

            if (request == null)
                return false;

            // Only requester can cancel
            if (request.RequestedByUserId != userId)
                return false;

            // Can only cancel Pending requests
            if (request.Status != "Pending")
                return false;

            request.Status = "Cancelled";

            await _context.SaveChangesAsync();
            return true;
        }
        // Add this helper method
        private static List<string> GetCompatibleBloodGroups(string donorBloodGroup)
        {
            return donorBloodGroup switch
            {
                "O-" => new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" },
                "O+" => new List<string> { "A+", "B+", "AB+", "O+" },
                "A-" => new List<string> { "A+", "A-", "AB+", "AB-" },
                "A+" => new List<string> { "A+", "AB+" },
                "B-" => new List<string> { "B+", "B-", "AB+", "AB-" },
                "B+" => new List<string> { "B+", "AB+" },
                "AB-" => new List<string> { "AB+", "AB-" },
                "AB+" => new List<string> { "AB+" },
                _ => new List<string>()
            };
        }
    }
}