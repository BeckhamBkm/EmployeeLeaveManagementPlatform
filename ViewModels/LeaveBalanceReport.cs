namespace EmployeeLeaveManagementSystem.ViewModels;

public class LeaveBalanceReport
{
    public required string EmployeeName { get; set; } 
    public required string Department { get; set; } 
    public required string LeaveType { get; set; } 
    public int TotalEntitledDays { get; set; }
    public int DaysUsed { get; set; }
    public int DaysRemaining { get; set; }
    public int PendingRequests { get; set; }
    public int DepartmentLeaveRank { get; set; }
}
