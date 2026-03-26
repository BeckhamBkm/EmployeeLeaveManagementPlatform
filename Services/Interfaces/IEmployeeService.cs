using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.Services.Interfaces;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync();
}
