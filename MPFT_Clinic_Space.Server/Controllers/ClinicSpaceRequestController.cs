using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;
using System.Security.Claims;

namespace MPFT_Clinic_Space.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicSpaceRequestController : ControllerBase
    {
        private readonly IClinicSpaceRequestService _requestService;
        public ClinicSpaceRequestController(IClinicSpaceRequestService requestService)
        {
            _requestService = requestService;
        }


        [Authorize(Roles = "Requester")]
        [HttpPost("CreateRequest")]
        public async Task<IActionResult> CreateNewRequest(CreateRequestDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var requesterId))
                return Unauthorized();

            var date = DateTime.UtcNow;
            var result = await _requestService.CreateNewRequest(dto, requesterId, date);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        [Authorize(Roles = "Requester, Admin")]
        [HttpGet("GetRequestList")]
        public async Task<IActionResult> GetRequestList()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var requesterId))
                return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role)!;
            var result = await _requestService.GetRequestList(requesterId, role);
            return Ok(result);
        }

        [Authorize(Roles = "Requester, Admin")]
        [HttpGet("GetRequestById/{requestId}")]
        public async Task<IActionResult> GetRequestById(int requestId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role)!;
            var result = await _requestService.GetRequestById(requestId, userId, role);
            if (!result.IsSuccess)
                return NotFound(result);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("RequestApproval")]
        public async Task<IActionResult> RequestApproval(RequestApprovalDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var adminId))
                return Unauthorized();
            var result = await _requestService.RequestApproval(dto, adminId);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }
    }
}
