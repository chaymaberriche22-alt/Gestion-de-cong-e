using Microsoft.EntityFrameworkCore;
using LeaveManagement.API.Data;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ApplicationDbContext _context;

        public LeaveRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequestsAsync()
        {
            var requests = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.Approver)
                .OrderByDescending(lr => lr.SubmittedDate)
                .ToListAsync();

            return requests.Select(MapToDto);
        }

        public async Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(int id)
        {
            var request = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.Approver)
                .FirstOrDefaultAsync(lr => lr.Id == id);

            return request is null ? null : MapToDto(request);
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeIdAsync(int employeeId)
        {
            var requests = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.Approver)
                .Where(lr => lr.EmployeeId == employeeId)
                .OrderByDescending(lr => lr.SubmittedDate)
                .ToListAsync();

            return requests.Select(MapToDto);
        }

        public async Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestRequest request)
        {
            var employee = await _context.Employees.FindAsync(request.EmployeeId)
                ?? throw new ArgumentException("Employee not found");

            var daysRequested = CalculateDaysDifference(request.StartDate, request.EndDate);

            var leaveRequest = new LeaveRequest
            {
                EmployeeId = request.EmployeeId,
                LeaveType = request.LeaveType,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                DaysRequested = daysRequested,
                Reason = request.Reason,
                Status = LeaveStatus.PENDING,
                SubmittedDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _context.LeaveRequests.Add(leaveRequest);
            await _context.SaveChangesAsync();

            await _context.Entry(leaveRequest).Reference(lr => lr.Employee).LoadAsync();

            return MapToDto(leaveRequest);
        }

        public async Task<LeaveRequestDto?> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestRequest request, int approverId)
        {
            var leaveRequest = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .FirstOrDefaultAsync(lr => lr.Id == id);

            if (leaveRequest is null) return null;

            var oldStatus = leaveRequest.Status;

            leaveRequest.Status = request.Status;
            leaveRequest.RejectionReason = request.RejectionReason;
            leaveRequest.Comments = request.Comments;
            leaveRequest.UpdatedAt = DateTime.UtcNow;

            if (request.Status == LeaveStatus.APPROVED)
            {
                leaveRequest.ApprovedBy = approverId;
                leaveRequest.ApprovedDate = DateTime.UtcNow;

                if (oldStatus != LeaveStatus.APPROVED)
                {
                    leaveRequest.Employee.RemainingLeaveDays =
                        Math.Max(0, leaveRequest.Employee.RemainingLeaveDays - leaveRequest.DaysRequested);
                }
            }
            else if (oldStatus == LeaveStatus.APPROVED && request.Status != LeaveStatus.APPROVED)
            {
                leaveRequest.Employee.RemainingLeaveDays += leaveRequest.DaysRequested;
                leaveRequest.ApprovedBy = null;
                leaveRequest.ApprovedDate = null;
            }

            await _context.SaveChangesAsync();

            await _context.Entry(leaveRequest).Reference(lr => lr.Approver).LoadAsync();

            return MapToDto(leaveRequest);
        }

        public async Task<bool> DeleteLeaveRequestAsync(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest is null) return false;

            _context.LeaveRequests.Remove(leaveRequest);
            await _context.SaveChangesAsync();

            return true;
        }

        private static int CalculateDaysDifference(DateTime startDate, DateTime endDate) =>
            (int)Math.Ceiling((endDate - startDate).TotalDays) + 1;

        private static LeaveRequestDto MapToDto(LeaveRequest request) =>
            new()
            {
                Id = request.Id,
                EmployeeId = request.EmployeeId,
                EmployeeName = $"{request.Employee.FirstName} {request.Employee.LastName}",
                LeaveType = request.LeaveType,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                DaysRequested = request.DaysRequested,
                Reason = request.Reason,
                Status = request.Status,
                SubmittedDate = request.SubmittedDate,
                ApprovedBy = request.ApprovedBy,
                ApproverName = request.Approver != null ? $"{request.Approver.FirstName} {request.Approver.LastName}" : null,
                ApprovedDate = request.ApprovedDate,
                RejectionReason = request.RejectionReason,
                Comments = request.Comments
            };
    }
}
