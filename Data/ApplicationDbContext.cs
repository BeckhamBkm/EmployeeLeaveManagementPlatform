using EmployeeLeaveManagementSystem.Data.Configurations;
using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace EmployeeLeaveManagementSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<LeaveType> LeaveTypes { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<LeaveBalanceReport> LeaveBalanceReports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
        modelBuilder.ApplyConfiguration(new LeaveTypeConfiguration());
        modelBuilder.ApplyConfiguration(new LeaveRequestConfiguration());

        modelBuilder.Entity<LeaveBalanceReport>().HasNoKey();
    }
    
}
