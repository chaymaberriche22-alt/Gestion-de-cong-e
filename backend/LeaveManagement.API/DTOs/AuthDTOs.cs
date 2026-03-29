using System.ComponentModel.DataAnnotations;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.DTOs
{
  
    
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }


 
    public class LoginResponse
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public int? EmployeeId { get; set; }
        public string Token { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.EMPLOYEE;

        public string? Department { get; set; }
        public string? Position { get; set; }
        public DateTime? HireDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "TotalLeaveDays must be positive.")]
        public int? TotalLeaveDays { get; set; }
    }
}
