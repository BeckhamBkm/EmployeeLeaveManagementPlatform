using EmployeeLeaveManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeLeaveManagementSystem.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> e)
    {
        e.HasIndex(f => f.FullName);
        e.HasIndex(e => e.Email).IsUnique();
        e.Property(x => x.Id);
        e.Property(x => x.FullName).IsRequired().HasMaxLength(100);
        e.Property(x => x.Email).IsRequired();
        e.Property(x => x.Department).IsRequired();
        e.Property(x => x.IsManager);

        e.HasData(
        new Employee
        {
            Id = 1,
            FullName = "Cancelo",
            Email = "JoaoCancelo@outlook.co.za",
            Department = "Finance",
            IsManager = false,
            CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
        },
        new Employee
        {
            Id = 2,
            FullName = "Oratile",
            Email = "OratileM@outlook.co.za",
            Department = "Human Resources",
            IsManager = false,
            CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
        },
        new Employee
        {
            Id = 3,
            FullName = "Tumelo",
            Email = "TumeloL@outlook.co.za",
            Department = "Information Technology",
            IsManager = false,
            CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
        },
        new Employee
        {
            Id = 4,
            FullName = "Lerato",
            Email = "LeratoT@outlook.co.za",
            Department = "Marketing",
            IsManager = false,
            CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
        },
        new Employee
        {
            Id = 5,
            FullName = "Bokang",
            Email = "BokangModise@outlook.co.za",
            Department = "Human Resources",
            IsManager = true,
            CreatedDate = new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271),
        });

    }
}
