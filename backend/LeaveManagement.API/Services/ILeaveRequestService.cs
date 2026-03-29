using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Services
{
    public interface ILeaveRequestService
    {
 
      
        Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequestsAsync();

     
        Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(int id);

 
       
        Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeIdAsync(int employeeId);


        Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestRequest request);

      
        Task<LeaveRequestDto?> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestRequest request, int approverId);

      
        Task<bool> DeleteLeaveRequestAsync(int id);
    }
}
