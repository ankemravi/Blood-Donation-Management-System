using BloodWebsite.DTOs;
using BloodWebsite.Models;
using BloodWebsite.Repositories.Interfaces;
using BloodWebsite.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BloodBridgeAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IConfiguration _configuration;

        public AuthService(
            IAuthRepository repository,
            IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<string> RegisterAsync(RegisterRequestDto dto)
        {
            var existingUser = await _repository
                .GetUserByPhoneNumberAsync(dto.PhoneNumber);

            if (existingUser != null)
            {
                return "Phone number already exists";
            }

            var user = new Register
            {
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                BloodGroup = dto.BloodGroup,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                City = dto.City,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddUserAsync(user);

            await _repository.SaveChangesAsync();

            return "Registration successful";
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto dto)
        {
            var user = await _repository
                .GetUserByPhoneNumberAsync(dto.PhoneNumber);

            if (user == null)
            {
                return null;
            }

            bool isPasswordValid = BCrypt.Net.BCrypt
                .Verify(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                return null;
            }

            var token = GenerateJwtToken(user);

            return new AuthResponseDto
            {
                Token = token,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber
            };
        }

        private string GenerateJwtToken(Register user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim("phone", user.PhoneNumber),
                new Claim("name", user.FullName)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
        public async Task<bool> ToggleAvailabilityAsync(int userId)
        {
            var user = await _repository.GetUserByIdAsync(userId);

            if (user == null) return false;

            user.IsAvailableDonor = !user.IsAvailableDonor;

            await _repository.SaveChangesAsync();

            return user.IsAvailableDonor;
        }
    }
}