using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.ViewModels;

namespace EmployeeLeaveManagementSystem.Services.Interfaces;

public interface ILeaveRequestService
{
    Task<List<LeaveRequestListViewModel>> GetAllAsync(string name,string status, int page, int pageSize);
    Task CreateAsync(LeaveRequestCreateViewModel request);
    Task<LeaveRequest?> GetByIdAsync(int id);
    Task ApproveAsync(int id, int reviewerId);
    Task RejectAsync(int id, int reviewerId);
}
