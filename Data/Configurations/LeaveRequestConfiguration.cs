using EmployeeLeaveManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace EmployeeLeaveManagementSystem.Data.Configurations;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> lr)
    {
        lr.HasOne(e => e.Employee)
        .WithMany(r => r.LeaveRequests)
        .HasForeignKey(fk => fk.EmployeeId)
        .OnDelete(DeleteBehavior.Restrict);

        lr.HasOne(lt => lt.LeaveType)
        .WithMany(l => l.LeaveReuqests)
        .HasForeignKey(f => f.LeaveTypeId);

        lr.HasOne(rb => rb.ReviewedBy)
        .WithMany(rr => rr.ReviewRequests)
        .HasForeignKey(rvb => rvb.ReviewedById)
        .OnDelete(DeleteBehavior.Restrict);

        lr.Property(x => x.Id);
        lr.Property(x => x.EmployeeId);
        lr.Property(x => x.LeaveTypeId);
        lr.Property(x => x.StartDate);
        lr.Property(x => x.EndDate);
        lr.Property(x => x.Reason).HasMaxLength(500);
        lr.Property(x => x.Status);
        lr.Property(x => x.ReviewedById);
        lr.Property(x => x.ReviewedDate);
        lr.Property(x => x.CreatedDate);


        lr.HasData(
       new
       {
           Id = 1,
           EmployeeId = 1,
           LeaveTypeId = 1,
           StartDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           EndDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           Reason = "Vaccation",
           Status = LeaveStatuses.REJECTED,
           ReviewedById = 5,
           ReviewedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
       },
       new
       {
           Id = 2,
           EmployeeId = 3,
           LeaveTypeId = 2,
           StartDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           EndDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           Reason = "Sickness",
           Status = LeaveStatuses.APPROVED,
           ReviewedById = 5,
           ReviewedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
       },
       new
       {
           Id = 3,
           EmployeeId = 1,
           LeaveTypeId = 3,
           StartDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           EndDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           Reason = "Paternity",
           Status = LeaveStatuses.PENDING,
           ReviewedById = 5,
           ReviewedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
           CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
       });
    }
    
}
