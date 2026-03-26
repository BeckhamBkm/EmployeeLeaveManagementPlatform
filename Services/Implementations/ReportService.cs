using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Services.Interfaces;
using EmployeeLeaveManagementSystem.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementSystem.Services.Implementations;

public class ReportService(ApplicationDbContext context) : IReportService
{
    private readonly ApplicationDbContext _context = context;
    public async Task<List<LeaveBalanceReport>> GetLeaveBalancesAsync(int? employeeId = null)
    {
        var param = new SqlParameter("@EmployeeId", employeeId ?? (object)DBNull.Value);

        var results = await _context.Set<LeaveBalanceReport>()
            .FromSqlRaw("EXEC SP_GetLeaveBalanceReport @EmployeeId", param)
            .ToListAsync();

        return results;
    }
}
