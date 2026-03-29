using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagement.API.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public LeaveType LeaveType { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        public int DaysRequested { get; set; }
        
        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;
        
        [Required]
        public LeaveStatus Status { get; set; } = LeaveStatus.PENDING;
        
        [Required]
        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;
        
        public int? ApprovedBy { get; set; }
        
        public DateTime? ApprovedDate { get; set; }
        
        [MaxLength(500)]
        public string? RejectionReason { get; set; }
        
        [MaxLength(1000)]
        public string? Comments { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; } = null!;
        
        [ForeignKey("ApprovedBy")]
        public User? Approver { get; set; }
    }
    
    public enum LeaveType
    {
        ANNUAL,
        SICK,
        PERSONAL,
        MATERNITY,
        PATERNITY,
        EMERGENCY
    }
    
    public enum LeaveStatus
    {
        PENDING,
        APPROVED,
        REJECTED,
        CANCELLED
    }
}


