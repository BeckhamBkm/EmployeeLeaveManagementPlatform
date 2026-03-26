using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.Services.Interfaces;

public interface ILeaveTypeService
{
    Task<List<LeaveType>> GetAllAsync();
}
