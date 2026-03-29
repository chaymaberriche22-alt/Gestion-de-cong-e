using System.ComponentModel.DataAnnotations;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.DTOs
{
  
    public class LeaveRequestDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DaysRequested { get; set; }
        public string Reason { get; set; } = string.Empty;
        public LeaveStatus Status { get; set; }
        public DateTime SubmittedDate { get; set; }
        public int? ApprovedBy { get; set; }
        public string? ApproverName { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? RejectionReason { get; set; }
        public string? Comments { get; set; }
    }

    public class CreateLeaveRequestRequest
    {
        [Required(ErrorMessage = "EmployeeId is required.")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "LeaveType is required.")]
        public LeaveType LeaveType { get; set; }

        [Required(ErrorMessage = "StartDate is required.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "EndDate is required.")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Reason is required.")]
        [MaxLength(1000, ErrorMessage = "Reason cannot exceed 1000 characters.")]
        public string Reason { get; set; } = string.Empty;
    }

  
    public class UpdateLeaveRequestRequest
    {
        [Required(ErrorMessage = "Status is required.")]
        public LeaveStatus Status { get; set; }

        [MaxLength(500, ErrorMessage = "RejectionReason cannot exceed 500 characters.")]
        public string? RejectionReason { get; set; }

        [MaxLength(1000, ErrorMessage = "Comments cannot exceed 1000 characters.")]
        public string? Comments { get; set; }
    }
}
