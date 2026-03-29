using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Services;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly ILeaveRequestService _leaveRequestService;

        public LeaveRequestsController(ILeaveRequestService leaveRequestService)
        {
            _leaveRequestService = leaveRequestService;
        }

        /// <summary>
        /// Get all leave requests (admin) or user's own requests
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<LeaveRequestDto>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequests()
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            IEnumerable<LeaveRequestDto> requests;

            if (userRole == "ADMIN")
            {
                requests = await _leaveRequestService.GetAllLeaveRequestsAsync();
            }
            else
            {
                var employeeId = GetEmployeeIdFromClaims();
                if (employeeId == null) return Forbid();

                requests = await _leaveRequestService.GetLeaveRequestsByEmployeeIdAsync(employeeId.Value);
            }

            return Ok(requests);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LeaveRequestDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<LeaveRequestDto>> GetLeaveRequest(int id)
        {
            var request = await _leaveRequestService.GetLeaveRequestByIdAsync(id);
            if (request == null) return NotFound();

            if (!CanAccessRequest(request)) return Forbid();

            return Ok(request);
        }

        [HttpPost]
        [ProducesResponseType(typeof(LeaveRequestDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<LeaveRequestDto>> CreateLeaveRequest([FromBody] CreateLeaveRequestRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (!CanCreateRequest(request)) return Forbid("Vous ne pouvez créer que vos propres demandes");

            var leaveRequest = await _leaveRequestService.CreateLeaveRequestAsync(request);
            return CreatedAtAction(nameof(GetLeaveRequest), new { id = leaveRequest.Id }, leaveRequest);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(typeof(LeaveRequestDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<LeaveRequestDto>> UpdateLeaveRequest(int id, [FromBody] UpdateLeaveRequestRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var approverId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var leaveRequest = await _leaveRequestService.UpdateLeaveRequestAsync(id, request, approverId);

            if (leaveRequest == null) return NotFound();

            return Ok(leaveRequest);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> DeleteLeaveRequest(int id)
        {
            var request = await _leaveRequestService.GetLeaveRequestByIdAsync(id);
            if (request == null) return NotFound();

            if (!CanDeleteRequest(request)) return Forbid();

            var result = await _leaveRequestService.DeleteLeaveRequestAsync(id);
            if (!result) return NotFound();

            return NoContent();
        }

        [HttpGet("employee/{employeeId}")]
        [ProducesResponseType(typeof(IEnumerable<LeaveRequestDto>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsByEmployee(int employeeId)
        {
            if (!CanAccessEmployee(employeeId)) return Forbid();

            var requests = await _leaveRequestService.GetLeaveRequestsByEmployeeIdAsync(employeeId);
            return Ok(requests);
        }


        private int? GetEmployeeIdFromClaims()
        {
            var employeeIdClaim = User.FindFirstValue("EmployeeId");
            if (string.IsNullOrEmpty(employeeIdClaim) || !int.TryParse(employeeIdClaim, out var employeeId))
                return null;
            return employeeId;
        }

        private bool CanAccessRequest(LeaveRequestDto request)
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            if (userRole == "ADMIN") return true;

            var employeeId = GetEmployeeIdFromClaims();
            return employeeId.HasValue && request.EmployeeId == employeeId.Value;
        }

        private bool CanCreateRequest(CreateLeaveRequestRequest request)
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            if (userRole == "ADMIN") return true;

            var employeeId = GetEmployeeIdFromClaims();
            return employeeId.HasValue && request.EmployeeId == employeeId.Value;
        }

        private bool CanDeleteRequest(LeaveRequestDto request)
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            if (userRole == "ADMIN") return true;

            var employeeId = GetEmployeeIdFromClaims();
            return employeeId.HasValue && request.EmployeeId == employeeId.Value && request.Status == LeaveStatus.PENDING;
        }

        private bool CanAccessEmployee(int employeeId)
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            if (userRole == "ADMIN") return true;

            var currentEmployeeId = GetEmployeeIdFromClaims();
            return currentEmployeeId.HasValue && currentEmployeeId.Value == employeeId;
        }
    }
}
