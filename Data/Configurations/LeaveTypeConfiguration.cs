using EmployeeLeaveManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace EmployeeLeaveManagementSystem.Data.Configurations;

public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    public void Configure(EntityTypeBuilder<LeaveType> l)
    {

        l.Property(x => x.Id);
        l.Property(x => x.Name).IsRequired();
        l.Property(x => x.DefaultDays);

        l.HasData(
        new LeaveType
        {
            Id = 1,
            DefaultDays = 21,
            Name = "Annual"
        },
        new LeaveType
        {
            Id = 2,
            DefaultDays = 30,
            Name = "Sick"
        },
        new LeaveType
        {
            Id = 3,
            DefaultDays = 3,
            Name = "Family Responsibilty"
        });
    }
    
}
