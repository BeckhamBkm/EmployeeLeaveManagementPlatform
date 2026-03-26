using EmployeeLeaveManagementSystem.Data.Mappings;
using EmployeeLeaveManagementSystem.Models.Validators;
using EmployeeLeaveManagementSystem.Services.Implementations;
using EmployeeLeaveManagementSystem.Services.Interfaces;
using EmployeeLeaveManagementSystem.ViewModels;
using FluentValidation;

namespace EmployeeLeaveManagementSystem.Services;

public static class DependencyInjectionConfiguration
{
    public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService,EmployeeService>();
        services.AddScoped<ILeaveTypeService,LeaveTypeService>();
        services.AddScoped<ILeaveRequestService,LeaveRequestService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddAutoMapper(cfg => { }, typeof(LeaveRequestMappingProfile).Assembly);

        services.AddScoped<IValidator<LeaveRequestCreateViewModel>, LeaveRequestCreateValidator>();

        return services;
    }
}
