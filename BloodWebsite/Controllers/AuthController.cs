using BloodWebsite.Data;
using BloodWebsite.DTOs;
using BloodWebsite.Helpers;
using BloodWebsite.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BloodWebsite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        private readonly AppDbContext _context;

        public AuthController(IAuthService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var result = await _service.RegisterAsync(dto);

            if (result == "Phone number already exists")
            {
                return BadRequest(new
                {
                    message = result
                });
            }

            return Ok(new
            {
                message = result
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var result = await _service.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid phone number or password"
                });
            }

            return Ok(result);
        }
        [Authorize]
        [HttpPut("toggle-availability")]
        public async Task<IActionResult> ToggleAvailability()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _service.ToggleAvailabilityAsync(userId);

            return Ok(new { message = $"Availability updated. IsAvailable: {result}" });
        }
        [Authorize]
        [HttpGet("debug-available")]
        public async Task<IActionResult> DebugAvailable()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var donor = await _context.Registers
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (donor == null)
                return NotFound("Donor not found");

            var allPendingRequests = await _context.BloodRequests
                .Where(r => r.Status == "Pending")
                .ToListAsync();

            var debugInfo = new
            {
                DonorId = donor.Id,
                DonorName = donor.FullName,
                DonorBloodGroup = donor.BloodGroup,
                DonorLat = donor.Latitude,
                DonorLng = donor.Longitude,
                IsAvailable = donor.IsAvailableDonor,
                LastDonatedAt = donor.LastDonatedAt,

                TotalPendingRequests = allPendingRequests.Count,

                Requests = allPendingRequests.Select(r => new
                {
                    r.Id,
                    r.BloodGroupNeeded,
                    r.Status,
                    r.Latitude,
                    r.Longitude,
                    r.RequestedByUserId,
                    BloodGroupMatch = r.BloodGroupNeeded == donor.BloodGroup,
                    NotOwnRequest = r.RequestedByUserId != donor.Id,
                    Distance = DistanceHelper.CalculateDistance(
                        (double)donor.Latitude,
                        (double)donor.Longitude,
                        (double)r.Latitude,
                        (double)r.Longitude),
                    Within10Km = DistanceHelper.CalculateDistance(
                        (double)donor.Latitude,
                        (double)donor.Longitude,
                        (double)r.Latitude,
                        (double)r.Longitude) <= 10
                })
            };

            return Ok(debugInfo);
        }
    }
}
