using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class EmployeeModel
    {
        [Key]
      public  int EmployeeId { get; set; }
   
      public  string? Name { get; set; } = string.Empty;
        public  string? CNIC { get; set; } = string.Empty;
        public  string? Email { get; set; } = string.Empty;
        public  string? Department   { get; set; } = string.Empty;
        public  string? Designation   { get; set; } = string.Empty;
        public  bool IsActive { get; set; } = true;
        public  string? IdentityUserId { get; set; } = string.Empty;
    }
}
