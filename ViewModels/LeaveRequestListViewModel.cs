using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.ViewModels;

public class LeaveRequestListViewModel
{
    public int Id { get; set; }
    public required string EmployeeName { get; set; }
    public required string LeaveTypeName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public required LeaveStatuses Status { get; set; }
    public DateTime CreatedDate { get; set; }

}
