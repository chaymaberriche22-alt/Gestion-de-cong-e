using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Services
{
    public interface IEmployeeService
    {
    
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);

        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeRequest request);


        Task<EmployeeDto?> UpdateEmployeeAsync(int id, UpdateEmployeeRequest request);
        Task<bool> DeleteEmployeeAsync(int id);
    }
}
