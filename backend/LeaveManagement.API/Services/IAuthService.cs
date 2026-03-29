using LeaveManagement.API.DTOs;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services
{
    public interface IAuthService
    {
       
        Task<LoginResponse?> LoginAsync(LoginRequest request);

   
        Task<User?> RegisterAsync(RegisterRequest request);

    
        string GenerateJwtToken(User user);
    }
}
