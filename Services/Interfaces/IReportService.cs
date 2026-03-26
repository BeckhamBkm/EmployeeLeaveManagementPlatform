using EmployeeLeaveManagementSystem.ViewModels;

namespace EmployeeLeaveManagementSystem.Services.Interfaces;

public interface IReportService
{
    Task<List<LeaveBalanceReport>> GetLeaveBalancesAsync(int? employeeId = null);
}
