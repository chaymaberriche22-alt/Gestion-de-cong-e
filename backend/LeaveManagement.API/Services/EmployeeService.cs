using Microsoft.EntityFrameworkCore;
using LeaveManagement.API.Data;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Where(e => e.IsActive)
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .ToListAsync();

            return employees.Select(MapToDto);
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            return employee == null ? null : MapToDto(employee);
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeRequest request)
        {
            var employee = new Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Department = request.Department,
                Position = request.Position,
                HireDate = request.HireDate,
                TotalLeaveDays = request.TotalLeaveDays,
                RemainingLeaveDays = request.TotalLeaveDays,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return MapToDto(employee);
        }

        public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, UpdateEmployeeRequest request)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;

            if (request.FirstName != null) employee.FirstName = request.FirstName;
            if (request.LastName != null) employee.LastName = request.LastName;
            if (request.Email != null) employee.Email = request.Email;
            if (request.Department != null) employee.Department = request.Department;
            if (request.Position != null) employee.Position = request.Position;
            if (request.HireDate.HasValue) employee.HireDate = request.HireDate.Value;
            if (request.TotalLeaveDays.HasValue)
            {
                var difference = request.TotalLeaveDays.Value - employee.TotalLeaveDays;
                employee.TotalLeaveDays = request.TotalLeaveDays.Value;
                employee.RemainingLeaveDays += difference;
            }
            if (request.IsActive.HasValue) employee.IsActive = request.IsActive.Value;

            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(employee);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            employee.IsActive = false;
            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        private static EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Department = employee.Department,
                Position = employee.Position,
                HireDate = employee.HireDate,
                RemainingLeaveDays = employee.RemainingLeaveDays,
                TotalLeaveDays = employee.TotalLeaveDays,
                IsActive = employee.IsActive
            };
        }
    }
}
