using BloodWebsite.DTOs;
using BloodWebsite.DTOs.BloodRequest;
using BloodWebsite.Models;
using BloodWebsite.Repositories.Interfaces;
using BloodWebsite.Services.Interfaces;
using BloodWebsite.Helpers;

namespace BloodWebsite.Services
{
    public class BloodRequestService : IBloodRequestService
    {
        private readonly IBloodRequestRepository _bloodRequestRepository;

        public BloodRequestService(
            IBloodRequestRepository bloodRequestRepository)
        {
            _bloodRequestRepository = bloodRequestRepository;
        }

        public async Task<object> CreateBloodRequestAsync(int userId, CreateBloodRequestDto dto)
        {
            // Validate blood group
            if (!dto.IsValidBloodGroup())
                return new { Error = "Invalid blood group. Valid values: A+, A-, B+, B-, AB+, AB-, O+, O-" };

            var bloodRequest = new BloodRequest
            {
                RequestedByUserId = userId,
                BloodGroupNeeded = dto.BloodGroupNeeded,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                HospitalName = dto.HospitalName,
                City = dto.City,
                UnitsRequired = dto.UnitsRequired,
                Description = dto.Description,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(6)
            };

            await _bloodRequestRepository.CreateRequestAsync(bloodRequest);

            return new
            {
                Message = "Blood request created successfully",
                RequestId = bloodRequest.Id
            };
        }

        public async Task<List<NearbyDonorDto>> GetNearbyDonorsAsync(int requestId)
        {
            var request = await _bloodRequestRepository.GetByIdAsync(requestId);

            if (request == null)
                return new List<NearbyDonorDto>();

            var donors = await _bloodRequestRepository
                .GetMatchingDonorsAsync(
                    request.BloodGroupNeeded,
                    request.RequestedByUserId);

            var nearbyDonors = new List<NearbyDonorDto>();

            foreach (var donor in donors)
            {
                double distance = DistanceHelper.CalculateDistance(
                    (double)request.Latitude,
                    (double)request.Longitude,
                    (double)donor.Latitude,
                    (double)donor.Longitude);

                if (distance <= 10)
                {
                    nearbyDonors.Add(new NearbyDonorDto
                    {
                        UserId = donor.Id,
                        FullName = donor.FullName,
                        BloodGroup = donor.BloodGroup ?? "",
                        DistanceKm = (decimal)Math.Round(distance, 2),
                        PhoneNumber = donor.PhoneNumber
                    });
                }
            }

            return nearbyDonors.OrderBy(x => x.DistanceKm).ToList();
        }

        public async Task<bool> AcceptBloodRequestAsync(
            int requestId, int donorUserId)
        {
            return await _bloodRequestRepository
                .AcceptBloodRequestAsync(requestId, donorUserId);
        }

        public async Task<bool> CompleteBloodRequestAsync(int requestId, int userId)
        {
            return await _bloodRequestRepository
                .CompleteBloodRequestAsync(requestId, userId);
        }

        public async Task<List<MyRequestResponseDto>> GetMyRequestsAsync(int userId)
        {
            return await _bloodRequestRepository.GetMyRequestsAsync(userId);
        }

        public async Task<List<MyDonationResponseDto>> GetMyDonationsAsync(int donorUserId)
        {
            return await _bloodRequestRepository.GetMyDonationsAsync(donorUserId);
        }

        public async Task<List<ActiveBloodRequestDto>> GetActiveBloodRequestsAsync()
        {
            return await _bloodRequestRepository.GetActiveBloodRequestsAsync();
        }

        public async Task<BloodRequestDetailsDto?> GetRequestDetailsAsync(int requestId)
        {
            return await _bloodRequestRepository.GetRequestDetailsAsync(requestId);
        }

        public async Task<List<BloodRequestDto>> GetAvailableRequestsAsync(int donorUserId)
        {
            return await _bloodRequestRepository
                .GetAvailableRequestsForDonorAsync(donorUserId);
        }
        public async Task<bool> CancelRequestAsync(int requestId, int userId)
        {
            return await _bloodRequestRepository
                .CancelRequestAsync(requestId, userId);
        }
    }
}