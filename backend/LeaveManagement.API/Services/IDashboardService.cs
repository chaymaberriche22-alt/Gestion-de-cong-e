using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<IEnumerable<NotificationDto>> GetNotificationsAsync();
    }
}


