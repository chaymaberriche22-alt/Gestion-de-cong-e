using System.ComponentModel.DataAnnotations;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.DTOs
{

    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public int RemainingLeaveDays { get; set; }
        public int TotalLeaveDays { get; set; }
        public bool IsActive { get; set; }
    }

  
    public class CreateEmployeeRequest
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Position { get; set; } = string.Empty;

        [Required]
        public DateTime HireDate { get; set; }

        [Required]
        [Range(1, 365, ErrorMessage = "Total leave days must be between 1 and 365.")]
        public int TotalLeaveDays { get; set; }
    }


    public class UpdateEmployeeRequest
    {
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [EmailAddress]
        [MaxLength(255)]
        public string? Email { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(100)]
        public string? Position { get; set; }

        public DateTime? HireDate { get; set; }

        [Range(1, 365, ErrorMessage = "Total leave days must be between 1 and 365.")]
        public int? TotalLeaveDays { get; set; }

        public bool? IsActive { get; set; }
    }
}
