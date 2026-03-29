using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.API.DTOs
{
  
    public class DashboardStatsDto
    {
        public int TotalEmployees { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int TotalLeaveDaysUsed { get; set; }

   
        public double AverageLeaveDaysPerEmployee { get; set; }
    }

  
    public class NotificationDto
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = "info";

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
