using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementSystem.Models;

public class Employee
{
    public int Id { get; set; }

    public required string FullName { get; set; }

    public required string Email { get; set; }
    public required string Department { get; set; }
    public bool IsManager { get; set; } = false;

    public DateTime CreatedDate { get; set; }


    //Navigation Properties
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = [];
    public ICollection<LeaveRequest> ReviewRequests { get; set; } = [];
}
