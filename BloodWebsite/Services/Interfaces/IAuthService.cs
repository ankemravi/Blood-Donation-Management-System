using BloodWebsite.DTOs;

namespace BloodWebsite.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterRequestDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginRequestDto dto);
        Task<bool> ToggleAvailabilityAsync(int userId);  // Add this
    }
}