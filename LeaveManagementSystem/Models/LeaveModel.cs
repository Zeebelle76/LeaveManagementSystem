using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagementSystem.Models
{
    public class LeaveModel
    {
        [Key]
      public int  LeaveId { get; set; }
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }

        public virtual EmployeeModel? Employee { get; set; }
       
        public string? LeaveType { get; set; } = string.Empty;
      public DateTime StartDate { get; set; }
      public DateTime EndDate { get; set; }
      public string? Reason { get; set; }
      public string? Status { get; set; } = "Pending";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
