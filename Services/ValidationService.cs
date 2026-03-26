using EmployeeLeaveManagementSystem.Models.Validators;
using EmployeeLeaveManagementSystem.ViewModels;
using FluentValidation;

namespace EmployeeLeaveManagementSystem.Services;

public static class ValidationService
{
    public static IServiceCollection AddValidations(this IServiceCollection services)
    {
        services.AddScoped<IValidator<LeaveRequestCreateViewModel>, LeaveRequestCreateValidator>();

        return services;
    }
}
