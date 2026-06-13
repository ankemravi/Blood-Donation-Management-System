using BloodWebsite.Models;

namespace BloodWebsite.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<Register?> GetUserByPhoneNumberAsync(string phoneNumber);
        Task<Register?> GetUserByIdAsync(int id);  // Add this
        Task AddUserAsync(Register user);
        Task SaveChangesAsync();
    }
}