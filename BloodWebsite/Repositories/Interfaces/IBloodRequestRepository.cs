using BloodWebsite.DTOs.BloodRequest;
using BloodWebsite.Models;

namespace BloodWebsite.Repositories.Interfaces
{
    public interface IBloodRequestRepository
    {
        Task<BloodRequest> CreateRequestAsync(BloodRequest request);
        Task<BloodRequest?> GetByIdAsync(int id);
        Task SaveChangesAsync();

        Task<List<Register>> GetMatchingDonorsAsync(string bloodGroup, int requestUserId);

        Task<bool> AcceptBloodRequestAsync(int requestId, int donorUserId);
        Task<bool> CompleteBloodRequestAsync(int requestId, int userId);

        Task<List<MyRequestResponseDto>> GetMyRequestsAsync(int userId);
        Task<List<MyDonationResponseDto>> GetMyDonationsAsync(int donorUserId);
        Task<List<ActiveBloodRequestDto>> GetActiveBloodRequestsAsync();
        Task<BloodRequestDetailsDto?> GetRequestDetailsAsync(int requestId);
        Task<List<BloodRequestDto>> GetAvailableRequestsForDonorAsync(int donorUserId);

        // New: for background jobs
        Task ExpireOldRequestsAsync();
        Task ResetDonorAvailabilityAsync();
        Task<bool> CancelRequestAsync(int requestId, int userId);
    }
}