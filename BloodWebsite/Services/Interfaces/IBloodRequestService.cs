using BloodWebsite.DTOs;
using BloodWebsite.DTOs.BloodRequest;

namespace BloodWebsite.Services.Interfaces
{
    public interface IBloodRequestService
    {
        Task<object> CreateBloodRequestAsync(int userId, CreateBloodRequestDto dto);
        Task<List<NearbyDonorDto>> GetNearbyDonorsAsync(int requestId);
        Task<bool> AcceptBloodRequestAsync(int requestId, int donorUserId);
        Task<bool> CompleteBloodRequestAsync(int requestId, int userId);
        Task<List<MyRequestResponseDto>> GetMyRequestsAsync(int userId);
        Task<List<MyDonationResponseDto>> GetMyDonationsAsync(int donorUserId);
        Task<List<ActiveBloodRequestDto>> GetActiveBloodRequestsAsync();
        Task<BloodRequestDetailsDto?> GetRequestDetailsAsync(int requestId);
        Task<List<BloodRequestDto>> GetAvailableRequestsAsync(int donorUserId);
        Task<bool> CancelRequestAsync(int requestId, int userId);
    }
}