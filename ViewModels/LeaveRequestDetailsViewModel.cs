using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.ViewModels;

public class LeaveRequestDetailsViewModel
{
    public int Id { get; set; }
    public string EmployeeName { get; set; } = null!;
    public string Department { get; set; } = null!;
    public string LeaveTypeName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public LeaveStatuses Status { get; set; }
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedDate { get; set; }
    public DateTime CreatedDate { get; set; }
}
