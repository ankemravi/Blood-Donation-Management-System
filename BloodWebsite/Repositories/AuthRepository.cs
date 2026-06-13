using BloodWebsite.Data;
using BloodWebsite.Models;
using BloodWebsite.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodWebsite.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Register?> GetUserByPhoneNumberAsync(string phoneNumber)
        {
            return await _context.Registers
                .FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
        }

        public async Task<Register?> GetUserByIdAsync(int id)  // Add this
        {
            return await _context.Registers
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddUserAsync(Register user)
        {
            await _context.Registers.AddAsync(user);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}