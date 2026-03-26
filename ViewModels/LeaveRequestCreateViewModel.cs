using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.ViewModels;

public class LeaveRequestCreateViewModel
{
    public int EmployeeId { get; set; }
    public IEnumerable<Employee> Employees { get; set; } = [];

    public int LeaveTypeId { get; set; }
    public IEnumerable<LeaveType> LeaveTypes { get; set; } = [];

    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; } =  DateTime.UtcNow;

    public string? Reason { get; set; }

}
