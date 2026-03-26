using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementSystem.Services.Implementations;

public class EmployeeService(ApplicationDbContext context) : IEmployeeService
{
    private readonly ApplicationDbContext _context = context;
    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees.AsNoTracking().ToListAsync();
    }
}
