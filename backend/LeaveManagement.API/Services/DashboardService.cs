using Microsoft.EntityFrameworkCore;
using LeaveManagement.API.Data;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalEmployees = await _context.Employees.CountAsync(e => e.IsActive);
            var pendingRequests = await _context.LeaveRequests.CountAsync(lr => lr.Status == LeaveStatus.PENDING);
            var approvedRequests = await _context.LeaveRequests.CountAsync(lr => lr.Status == LeaveStatus.APPROVED);
            var rejectedRequests = await _context.LeaveRequests.CountAsync(lr => lr.Status == LeaveStatus.REJECTED);

            var totalLeaveDaysUsed = await _context.LeaveRequests
                .Where(lr => lr.Status == LeaveStatus.APPROVED)
                .SumAsync(lr => lr.DaysRequested);

            var averageLeaveDaysPerEmployee = totalEmployees > 0
                ? (double)totalLeaveDaysUsed / totalEmployees
                : 0;

            return new DashboardStatsDto
            {
                TotalEmployees = totalEmployees,
                PendingRequests = pendingRequests,
                ApprovedRequests = approvedRequests,
                RejectedRequests = rejectedRequests,
                TotalLeaveDaysUsed = totalLeaveDaysUsed,
                AverageLeaveDaysPerEmployee = Math.Round(averageLeaveDaysPerEmployee, 2)
            };
        }

        public async Task<IEnumerable<NotificationDto>> GetNotificationsAsync()
        {
            var notifications = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Where(lr => lr.Status == LeaveStatus.PENDING)
                .OrderByDescending(lr => lr.SubmittedDate)
                .Take(10)
                .Select(lr => new NotificationDto
                {
                    Id = lr.Id,
                    Title = "Nouvelle demande de congé",
                    Message = $"{lr.Employee.FirstName} {lr.Employee.LastName} a soumis une demande de {lr.DaysRequested} jour(s) de congé",
                    Type = "info",
                    IsRead = false,
                    CreatedAt = lr.SubmittedDate
                })
                .ToListAsync();

            // Add sample system notification
            notifications.Add(new NotificationDto
            {
                Id = 999,
                Title = "Système opérationnel",
                Message = "Le système de gestion des congés fonctionne correctement",
                Type = "success",
                IsRead = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            });

            return notifications.OrderByDescending(n => n.CreatedAt);
        }
    }
}
