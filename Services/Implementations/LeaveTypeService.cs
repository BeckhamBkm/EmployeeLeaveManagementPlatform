using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementSystem.Services.Implementations
{
    public class LeaveTypeService(ApplicationDbContext context) : ILeaveTypeService
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<List<LeaveType>> GetAllAsync()
        {
            return await _context.LeaveTypes.AsNoTracking().ToListAsync();
        }
    }
}
