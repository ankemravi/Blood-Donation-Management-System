using BloodWebsite.DTOs;
using BloodWebsite.DTOs.BloodRequest;
using BloodWebsite.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodWebsite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodRequestController : ControllerBase
    {
        private readonly IBloodRequestService _bloodRequestService;

        public BloodRequestController(
            IBloodRequestService bloodRequestService)
        {
            _bloodRequestService = bloodRequestService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateRequest(
            CreateBloodRequestDto dto)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            int userId = int.Parse(userIdClaim);

            var result =
                await _bloodRequestService
                    .CreateBloodRequestAsync(userId, dto);

            return Ok(result);
        }
        [Authorize]
        [HttpGet("{requestId}/nearby-donors")]
        public async Task<IActionResult> GetNearbyDonors(
            int requestId)
        {
            var donors =
                await _bloodRequestService
                    .GetNearbyDonorsAsync(requestId);

            return Ok(donors);
        }
        [Authorize]
        [HttpPost("accept/{requestId}")]
        public async Task<IActionResult> AcceptRequest(int requestId)
        {
            var donorUserId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _bloodRequestService
                .AcceptBloodRequestAsync(
                    requestId,
                    donorUserId);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Request already accepted or invalid"
                });
            }

            return Ok(new
            {
                message = "Request accepted successfully"
            });
        }
        [Authorize]
        [HttpPut("complete/{requestId}")]
        public async Task<IActionResult> CompleteRequest(int requestId)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _bloodRequestService
                .CompleteBloodRequestAsync(requestId, userId);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Only the requester can complete this request"
                });
            }

            return Ok(new { message = "Blood request completed successfully" });
        }
        [Authorize]
        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

            var result = await _bloodRequestService
                .GetMyRequestsAsync(userId);

            return Ok(result);
        }
        [Authorize]
        [HttpGet("my-donations")]
        public async Task<IActionResult> GetMyDonations()
        {
            var donorUserId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

            var result = await _bloodRequestService
                .GetMyDonationsAsync(donorUserId);

            return Ok(result);
        }
        [Authorize]
        [HttpGet("active")]
        public async Task<IActionResult>
    GetActiveRequests()
        {
            var result = await _bloodRequestService
                .GetActiveBloodRequestsAsync();

            return Ok(result);
        }
        [Authorize]
        [HttpGet("{requestId}")]
        public async Task<IActionResult>
    GetRequestDetails(int requestId)
        {
            var result = await _bloodRequestService
                .GetRequestDetailsAsync(requestId);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Blood request not found"
                });
            }

            return Ok(result);
        }
        [Authorize]
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableRequests()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _bloodRequestService.GetAvailableRequestsAsync(userId);

            return Ok(result);
        }
        [Authorize]
        [HttpPut("cancel/{requestId}")]
        public async Task<IActionResult> CancelRequest(int requestId)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _bloodRequestService
                .CancelRequestAsync(requestId, userId);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Only the requester can cancel a pending request"
                });
            }

            return Ok(new { message = "Blood request cancelled successfully" });
        }
    }
}